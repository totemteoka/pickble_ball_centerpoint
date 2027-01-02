// Mua gói một lần qua App Store bằng StoreKit 2. Kết quả xếp hàng thành chữ "loại|giá trị|..." để Store.cs đọc dần ở luồng của game, giống hệt Store.java.
import Foundation
import StoreKit

/// Hàng đợi chữ gửi sang game; nhiều luồng cùng dùng nên phải khoá.
final class PickleOut: @unchecked Sendable {
    static let shared = PickleOut()
    private let lock = NSLock()
    private var list: [String] = []
    func add(_ s: String) { lock.lock(); list.append(s); lock.unlock() }
    func next() -> String { lock.lock(); defer { lock.unlock() }; return list.isEmpty ? "" : list.removeFirst() }
}

@MainActor
final class PickleStore {
    static let shared = PickleStore()
    private var items: [String: Product] = [:]
    private var ids: [String] = []
    private var listener: Task<Void, Never>?
    private var buying = false

    func start(_ all: String) {
        ids = all.split(separator: ",").map(String.init)
        // Nghe giao dịch tới ngoài lúc bấm mua: người lớn vừa đồng ý, mua trên máy khác, lần trước chưa giao xong.
        if listener == nil {
            listener = Task { for await r in StoreKit.Transaction.updates { await PickleStore.shared.take(r, fresh: true) } }
        }
        Task { await self.load() }
        Task { _ = await self.owned() }
    }

    private func load() async {
        do {
            for p in try await Product.products(for: ids) { items[p.id] = p; PickleOut.shared.add("price|\(p.id)|\(p.displayPrice)") }
        } catch { PickleOut.shared.add("off|\(error.localizedDescription)") }
    }

    func buy(_ id: String) {
        if buying { return }
        guard let p = items[id] else { PickleOut.shared.add("fail|0"); return }
        buying = true
        Task {
            defer { self.buying = false }
            do {
                switch try await p.purchase() {
                case .success(let r): if await self.take(r, fresh: true) == false { PickleOut.shared.add("fail|1") }
                case .pending: PickleOut.shared.add("wait")
                case .userCancelled: PickleOut.shared.add("cancel")
                @unknown default: PickleOut.shared.add("fail|2")
                }
            } catch StoreKitError.userCancelled { PickleOut.shared.add("cancel")
            } catch { PickleOut.shared.add("fail|\(error.localizedDescription)") }
        }
    }

    /// Người chơi tự bấm khôi phục nên phải trả lời, kể cả khi không có gì.
    func restore() {
        Task {
            do { try await AppStore.sync() }
            catch StoreKitError.userCancelled { PickleOut.shared.add("cancel"); return }
            catch { let n = await self.owned(); PickleOut.shared.add(n > 0 ? "back|\(n)" : "fail|\(error.localizedDescription)"); return }
            let n = await self.owned(); PickleOut.shared.add("back|\(n)")
        }
    }

    private func owned() async -> Int {
        var n = 0
        for await r in StoreKit.Transaction.currentEntitlements { if await take(r, fresh: false) { n += 1 } }
        return n
    }

    /// Chỉ giao khi Apple ký đúng và chưa hoàn tiền. Phải báo đã giao (finish), không thì Apple gửi lại mỗi lần mở game.
    @discardableResult
    private func take(_ r: VerificationResult<StoreKit.Transaction>, fresh: Bool) async -> Bool {
        guard case .verified(let t) = r else { return false }
        if t.revocationDate == nil { PickleOut.shared.add((fresh ? "sold|" : "own|") + t.productID) }
        await t.finish()
        return t.revocationDate == nil
    }
}

@_cdecl("Pk_StoreStart") public func Pk_StoreStart(_ ids: UnsafePointer<CChar>) { let s = String(cString: ids); Task { @MainActor in PickleStore.shared.start(s) } }
@_cdecl("Pk_StoreBuy") public func Pk_StoreBuy(_ id: UnsafePointer<CChar>) { let s = String(cString: id); Task { @MainActor in PickleStore.shared.buy(s) } }
@_cdecl("Pk_StoreRestore") public func Pk_StoreRestore() { Task { @MainActor in PickleStore.shared.restore() } }
/// Chữ trả về do strdup cấp, IL2CPP tự giải phóng.
@_cdecl("Pk_StoreNext") public func Pk_StoreNext() -> UnsafeMutablePointer<CChar>? { return strdup(PickleOut.shared.next()) }
