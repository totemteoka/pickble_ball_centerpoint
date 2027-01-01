// Thông báo đẩy từ Firebase trên iPhone, gọi từ Phone.cs; giống hệt Push.java. Cần GoogleService-Info.plist và khoá APNs đã tải lên Firebase.
#import <FirebaseCore/FirebaseCore.h>
#import <FirebaseMessaging/FirebaseMessaging.h>
#import <UIKit/UIKit.h>

@interface PicklePush : NSObject <FIRMessagingDelegate>
@property(nonatomic, copy) NSString* lang; @property(nonatomic, copy) NSString* old; @property(nonatomic) BOOL on;
@end

@implementation PicklePush
+ (PicklePush*)shared { static PicklePush* s; static dispatch_once_t t; dispatch_once(&t, ^{ s = [PicklePush new]; }); return s; }
- (void)join
{
    FIRMessaging* m = FIRMessaging.messaging; [m subscribeToTopic:@"news" completion:^(NSError* e) { NSLog(@"[PUSH] %@", e ? e.localizedDescription : @"ready"); }];
    if (self.old.length > 0 && ![self.old isEqualToString:self.lang]) [m unsubscribeFromTopic:[@"news_" stringByAppendingString:self.old]];
    [m subscribeToTopic:[@"news_" stringByAppendingString:self.lang]];
}
/// Chỉ đăng ký chủ đề sau khi Apple đã cấp mã máy.
- (void)messaging:(FIRMessaging*)messaging didReceiveRegistrationToken:(NSString*)token { if (token && self.on) [self join]; }
@end

extern "C" void Pk_Push(int on, const char* lang, const char* old)
{
    static BOOL live = NO; if (![NSBundle.mainBundle pathForResource:@"GoogleService-Info" ofType:@"plist"]) { NSLog(@"[PUSH] no config"); return; }
    PicklePush* p = PicklePush.shared; p.on = on != 0; p.lang = [NSString stringWithUTF8String:lang]; p.old = [NSString stringWithUTF8String:old];
    if (!live) { live = YES; [FIRApp configure]; FIRMessaging.messaging.delegate = p; }
    FIRMessaging.messaging.autoInitEnabled = p.on; if (!p.on) { [FIRMessaging.messaging deleteTokenWithCompletion:^(NSError* e) {}]; return; }
    [UIApplication.sharedApplication registerForRemoteNotifications]; if (FIRMessaging.messaging.APNSToken && FIRMessaging.messaging.FCMToken) [p join];
}
