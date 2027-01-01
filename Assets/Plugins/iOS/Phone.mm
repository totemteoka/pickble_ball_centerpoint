// Đánh giá, chia sẻ và lời nhắc trên iPhone, gọi từ Phone.cs.
#import <StoreKit/StoreKit.h>
#import <UIKit/UIKit.h>
#import <UserNotifications/UserNotifications.h>

extern UIViewController* UnityGetGLViewController(void);

extern "C" {
void Pk_Review(void)
{
    for (UIScene* s in UIApplication.sharedApplication.connectedScenes)
        if (s.activationState == UISceneActivationStateForegroundActive && [s isKindOfClass:UIWindowScene.class]) { [SKStoreReviewController requestReviewInScene:(UIWindowScene*)s]; return; }
}

void Pk_Share(const char* path, const char* text)
{
    UIImage* img = [UIImage imageWithContentsOfFile:[NSString stringWithUTF8String:path]]; NSString* t = [NSString stringWithUTF8String:text]; if (!img) return;
    UIActivityViewController* v = [[UIActivityViewController alloc] initWithActivityItems:@[img, t] applicationActivities:nil]; UIViewController* top = UnityGetGLViewController();
    if (v.popoverPresentationController) { v.popoverPresentationController.sourceView = top.view; v.popoverPresentationController.sourceRect = CGRectMake(CGRectGetMidX(top.view.bounds), CGRectGetMidY(top.view.bounds), 1, 1); v.popoverPresentationController.permittedArrowDirections = 0; }
    [top presentViewController:v animated:YES completion:nil];
}

void Pk_Invite(const char* text)
{
    UIActivityViewController* v = [[UIActivityViewController alloc] initWithActivityItems:@[[NSString stringWithUTF8String:text]] applicationActivities:nil]; UIViewController* top = UnityGetGLViewController();
    if (v.popoverPresentationController) { v.popoverPresentationController.sourceView = top.view; v.popoverPresentationController.sourceRect = CGRectMake(CGRectGetMidX(top.view.bounds), CGRectGetMidY(top.view.bounds), 1, 1); v.popoverPresentationController.permittedArrowDirections = 0; }
    [top presentViewController:v animated:YES completion:nil];
}

void Pk_Ask(void)
{
    [UNUserNotificationCenter.currentNotificationCenter requestAuthorizationWithOptions:UNAuthorizationOptionAlert | UNAuthorizationOptionSound completionHandler:^(BOOL ok, NSError* e) {}];
}

void Pk_Remind(int n, int seconds, const char* title, const char* body)
{
    UNMutableNotificationContent* c = [UNMutableNotificationContent new]; c.title = [NSString stringWithUTF8String:title]; c.body = [NSString stringWithUTF8String:body]; c.sound = UNNotificationSound.defaultSound;
    UNTimeIntervalNotificationTrigger* t = [UNTimeIntervalNotificationTrigger triggerWithTimeInterval:MAX(60, seconds) repeats:NO];
    [UNUserNotificationCenter.currentNotificationCenter addNotificationRequest:[UNNotificationRequest requestWithIdentifier:[NSString stringWithFormat:@"pk%d", n] content:c trigger:t] withCompletionHandler:nil];
}

void Pk_Quiet(void)
{
    [UNUserNotificationCenter.currentNotificationCenter removeAllPendingNotificationRequests]; [UNUserNotificationCenter.currentNotificationCenter removeAllDeliveredNotifications];
}

void Pk_Buzz(int k)
{
    static UIImpactFeedbackGenerator* g[3]; if (!g[k]) g[k] = [[UIImpactFeedbackGenerator alloc] initWithStyle:k == 2 ? UIImpactFeedbackStyleHeavy : k == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleLight];
    [g[k] impactOccurred]; [g[k] prepare];
}
}
