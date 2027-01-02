// Quảng cáo AdMob trên iPhone, gọi từ Ads.cs; giống hệt Ads.java. Hỏi đồng ý trước (UMP, kèm bảng theo dõi của Apple nếu đã bật tin nhắn IDFA trong AdMob), được phép mới khởi động và tải.
#import <GoogleMobileAds/GoogleMobileAds.h>
#import <QuartzCore/QuartzCore.h>
#import <UIKit/UIKit.h>
#import <UserMessagingPlatform/UserMessagingPlatform.h>

extern UIViewController* UnityGetGLViewController(void);
enum { PkPop = 0, PkGift = 1 };

@interface PickleAds : NSObject <GADFullScreenContentDelegate>
@end

@implementation PickleAds
{
    NSMutableArray<NSString*>* _out; NSString* _ids[2]; id _ad[2]; CFTimeInterval _at[2]; BOOL _busy[2]; int _misses[2]; BOOL _asked, _on, _choices; int _showing;
}
+ (PickleAds*)shared { static PickleAds* s; static dispatch_once_t t; dispatch_once(&t, ^{ s = [PickleAds new]; }); return s; }
- (instancetype)init { if ((self = [super init])) _out = [NSMutableArray new]; return self; }

// Unity gọi từ luồng chính, quảng cáo cũng trả lời ở luồng chính nên không cần khoá.
- (void)add:(NSString*)s { [_out addObject:s]; }
- (NSString*)next { if (_out.count == 0) return @""; NSString* s = _out.firstObject; [_out removeObjectAtIndex:0]; return s; }
- (BOOL)choices { return _choices; }

/// Cài từ Xcode hoặc TestFlight thì dùng mã thử của Google, chỉ bản tải từ App Store mới hiện quảng cáo thật.
+ (BOOL)trial
{
#if TARGET_OS_SIMULATOR
    return YES;
#else
    if ([NSBundle.mainBundle pathForResource:@"embedded" ofType:@"mobileprovision"]) return YES;
#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Wdeprecated-declarations"
    return [NSBundle.mainBundle.appStoreReceiptURL.lastPathComponent isEqualToString:@"sandboxReceipt"];
#pragma clang diagnostic pop
#endif
}

- (void)startPop:(NSString*)pop gift:(NSString*)gift
{
    if (_asked) return; _asked = YES; BOOL t = [PickleAds trial]; _ids[PkPop] = t ? @"ca-app-pub-3940256099942544/4411468910" : pop; _ids[PkGift] = t ? @"ca-app-pub-3940256099942544/1712485313" : gift;
    [UMPConsentInformation.sharedInstance requestConsentInfoUpdateWithParameters:[UMPRequestParameters new] completionHandler:^(NSError* e) {
        if (e) { NSLog(@"[ADS] consent %@", e.localizedDescription); [self settle]; return; }
        [UMPConsentForm loadAndPresentIfRequiredFromViewController:UnityGetGLViewController() completionHandler:^(NSError* f) { if (f) NSLog(@"[ADS] consent %@", f.localizedDescription); [self settle]; }];
    }];
    // Khác Android: không khởi động sớm bằng câu trả lời cũ, để bảng hỏi của Apple luôn ra trước lần tải đầu tiên.
}

- (void)settle
{
    UMPConsentInformation* c = UMPConsentInformation.sharedInstance; _choices = c.privacyOptionsRequirementStatus == UMPPrivacyOptionsRequirementStatusRequired; if (_on || !c.canRequestAds) return; _on = YES;
    GADMobileAds.sharedInstance.requestConfiguration.maxAdContentRating = GADMaxAdContentRatingParentalGuidance;
    [GADMobileAds.sharedInstance startWithCompletionHandler:^(GADInitializationStatus* s) { dispatch_async(dispatch_get_main_queue(), ^{ [self load:PkPop]; [self load:PkGift]; }); }];
}

- (void)choose { [UMPConsentForm presentPrivacyOptionsFormFromViewController:UnityGetGLViewController() completionHandler:^(NSError* e) { [self settle]; }]; }

/// Google bỏ quảng cáo tải quá một tiếng nên cũ quá thì tải lại.
- (BOOL)ready:(int)k { if (!_ad[k]) return NO; if (CACurrentMediaTime() - _at[k] < 55 * 60) return YES; _ad[k] = nil; [self load:k]; return NO; }

- (void)load:(int)k
{
    if (_busy[k] || _ad[k]) return; _busy[k] = YES;
    void (^done)(id, NSError*) = ^(id ad, NSError* e) {
        self->_busy[k] = NO; if (ad && !e) { self->_ad[k] = ad; self->_at[k] = CACurrentMediaTime(); self->_misses[k] = 0; return; }
        NSLog(@"[ADS] load %d %@", k, e.localizedDescription); int n = MIN(5, self->_misses[k]++);   // thử lại thưa dần, 30 giây tới 16 phút
        dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)((30LL << n) * NSEC_PER_SEC)), dispatch_get_main_queue(), ^{ [self load:k]; });
    };
    if (k == PkPop) [GADInterstitialAd loadWithAdUnitID:_ids[k] request:[GADRequest request] completionHandler:^(GADInterstitialAd* a, NSError* e) { dispatch_async(dispatch_get_main_queue(), ^{ done(a, e); }); }];
    else [GADRewardedAd loadWithAdUnitID:_ids[k] request:[GADRequest request] completionHandler:^(GADRewardedAd* a, NSError* e) { dispatch_async(dispatch_get_main_queue(), ^{ done(a, e); }); }];
}

- (void)show:(int)k
{
    id ad = _ad[k]; UIViewController* top = UnityGetGLViewController(); if (!ad || top.presentedViewController) { [self add:@"fail"]; return; } _showing = k;
    if (k == PkPop) { GADInterstitialAd* a = ad; a.fullScreenContentDelegate = self; [a presentFromRootViewController:top]; }
    else { GADRewardedAd* a = ad; a.fullScreenContentDelegate = self; [a presentFromRootViewController:top userDidEarnRewardHandler:^{ [self add:@"reward"]; }]; }
}

- (void)adWillPresentFullScreenContent:(id<GADFullScreenPresentingAd>)ad { [self add:@"open"]; }
- (void)adDidDismissFullScreenContent:(id<GADFullScreenPresentingAd>)ad { _ad[_showing] = nil; [self add:@"shut"]; [self load:_showing]; }
- (void)ad:(id<GADFullScreenPresentingAd>)ad didFailToPresentFullScreenContentWithError:(NSError*)e { NSLog(@"[ADS] show %@", e.localizedDescription); _ad[_showing] = nil; [self add:@"fail"]; [self load:_showing]; }
@end

extern "C" {
void Pk_AdsStart(const char* pop, const char* gift) { [PickleAds.shared startPop:[NSString stringWithUTF8String:pop] gift:[NSString stringWithUTF8String:gift]]; }
int Pk_AdsReady(int k) { return [PickleAds.shared ready:k] ? 1 : 0; }
void Pk_AdsShow(int k) { [PickleAds.shared show:k]; }
int Pk_AdsChoices(void) { return PickleAds.shared.choices ? 1 : 0; }
void Pk_AdsChoose(void) { [PickleAds.shared choose]; }
/// Chữ trả về do strdup cấp, IL2CPP tự giải phóng.
const char* Pk_AdsNext(void) { return strdup(PickleAds.shared.next.UTF8String); }
}
