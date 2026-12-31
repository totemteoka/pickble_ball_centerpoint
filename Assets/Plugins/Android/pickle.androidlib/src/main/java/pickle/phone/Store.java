package pickle.phone;

import android.app.Activity;
import com.android.billingclient.api.AcknowledgePurchaseParams;
import com.android.billingclient.api.BillingClient;
import com.android.billingclient.api.BillingClientStateListener;
import com.android.billingclient.api.BillingFlowParams;
import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.PendingPurchasesParams;
import com.android.billingclient.api.ProductDetails;
import com.android.billingclient.api.Purchase;
import com.android.billingclient.api.QueryProductDetailsParams;
import com.android.billingclient.api.QueryPurchasesParams;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.ConcurrentLinkedQueue;

/** Mua gói một lần qua Google Play. Kết quả xếp hàng thành chữ "loại|giá trị|..." để Store.cs đọc dần ở luồng của game. */
public class Store {
    static final ConcurrentLinkedQueue<String> out = new ConcurrentLinkedQueue<>();
    static final Map<String, ProductDetails> items = new ConcurrentHashMap<>();
    static BillingClient client; static String[] ids;

    public static String next() { String s = out.poll(); return s == null ? "" : s; }

    public static void start(Activity a, String all) {
        a.runOnUiThread(() -> {
            if (client != null) { load(); owned(false); return; }
            ids = all.split(",");
            client = BillingClient.newBuilder(a.getApplicationContext()).setListener((r, list) -> {
                int c = r.getResponseCode();
                if (c == BillingClient.BillingResponseCode.OK && list != null) for (Purchase p : list) take(p, true);
                else if (c == BillingClient.BillingResponseCode.USER_CANCELED) out.add("cancel");
                else if (c == BillingClient.BillingResponseCode.ITEM_ALREADY_OWNED) owned(true);
                else out.add("fail|" + c);
            }).enablePendingPurchases(PendingPurchasesParams.newBuilder().enableOneTimeProducts().build()).enableAutoServiceReconnection().build();
            client.startConnection(new BillingClientStateListener() {
                @Override public void onBillingSetupFinished(BillingResult r) { if (r.getResponseCode() == BillingClient.BillingResponseCode.OK) { load(); owned(false); } else out.add("off|" + r.getResponseCode()); }
                @Override public void onBillingServiceDisconnected() { }
            });
        });
    }

    static void load() {
        List<QueryProductDetailsParams.Product> q = new ArrayList<>();
        for (String id : ids) q.add(QueryProductDetailsParams.Product.newBuilder().setProductId(id).setProductType(BillingClient.ProductType.INAPP).build());
        client.queryProductDetailsAsync(QueryProductDetailsParams.newBuilder().setProductList(q).build(), (r, res) -> {
            if (r.getResponseCode() != BillingClient.BillingResponseCode.OK) { out.add("off|" + r.getResponseCode()); return; }
            for (ProductDetails d : res.getProductDetailsList()) { ProductDetails.OneTimePurchaseOfferDetails o = offer(d); if (o != null) { items.put(d.getProductId(), d); out.add("price|" + d.getProductId() + "|" + o.getFormattedPrice()); } }
        });
    }

    static ProductDetails.OneTimePurchaseOfferDetails offer(ProductDetails d) {
        List<ProductDetails.OneTimePurchaseOfferDetails> l = d.getOneTimePurchaseOfferDetailsList();
        return l != null && !l.isEmpty() ? l.get(0) : d.getOneTimePurchaseOfferDetails();
    }

    public static void buy(Activity a, String id) {
        a.runOnUiThread(() -> {
            ProductDetails d = items.get(id); if (client == null || d == null) { out.add("fail|0"); return; }
            BillingFlowParams.ProductDetailsParams.Builder b = BillingFlowParams.ProductDetailsParams.newBuilder().setProductDetails(d);
            String token = offer(d).getOfferToken(); if (token != null && !token.isEmpty()) b.setOfferToken(token);
            List<BillingFlowParams.ProductDetailsParams> l = new ArrayList<>(); l.add(b.build());
            int c = client.launchBillingFlow(a, BillingFlowParams.newBuilder().setProductDetailsParamsList(l).build()).getResponseCode();
            if (c == BillingClient.BillingResponseCode.ITEM_ALREADY_OWNED) owned(true); else if (c != BillingClient.BillingResponseCode.OK) out.add("fail|" + c);
        });
    }

    public static void restore(Activity a) { a.runOnUiThread(() -> { if (client == null) out.add("fail|0"); else owned(true); }); }

    /** say: người chơi tự bấm khôi phục nên phải trả lời, kể cả khi không có gì. */
    static void owned(boolean say) {
        client.queryPurchasesAsync(QueryPurchasesParams.newBuilder().setProductType(BillingClient.ProductType.INAPP).build(), (r, list) -> {
            if (r.getResponseCode() != BillingClient.BillingResponseCode.OK) { if (say) out.add("fail|" + r.getResponseCode()); return; }
            int n = 0; for (Purchase p : list) { take(p, false); if (p.getPurchaseState() == Purchase.PurchaseState.PURCHASED) n++; }
            if (say) out.add("back|" + n);
        });
    }

    /** Chỉ giao khi tiền đã về. Phải xác nhận với Google trong 3 ngày, không thì bị hoàn tiền; lỡ hụt thì lần mở game sau làm lại. */
    static void take(Purchase p, boolean fresh) {
        if (p.getPurchaseState() == Purchase.PurchaseState.PENDING) { if (fresh) out.add("wait"); return; }
        if (p.getPurchaseState() != Purchase.PurchaseState.PURCHASED) return;
        for (String id : p.getProducts()) out.add((fresh ? "sold|" : "own|") + id);
        if (!p.isAcknowledged()) client.acknowledgePurchase(AcknowledgePurchaseParams.newBuilder().setPurchaseToken(p.getPurchaseToken()).build(), r -> { });
    }
}
