package pickle.phone;

import android.content.ContentProvider;
import android.content.ContentValues;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.os.ParcelFileDescriptor;
import android.provider.OpenableColumns;
import java.io.File;
import java.io.FileNotFoundException;

/** Chỉ cho app được chọn đọc đúng một tấm ảnh vừa chia sẻ. */
public class Picture extends ContentProvider {
    File file() { return new File(getContext().getCacheDir(), "share.png"); }
    @Override public boolean onCreate() { return true; }
    @Override public String getType(Uri u) { return "image/png"; }
    @Override public ParcelFileDescriptor openFile(Uri u, String mode) throws FileNotFoundException { return ParcelFileDescriptor.open(file(), ParcelFileDescriptor.MODE_READ_ONLY); }
    @Override public Cursor query(Uri u, String[] want, String s, String[] a, String o) {
        if (want == null) want = new String[] { OpenableColumns.DISPLAY_NAME, OpenableColumns.SIZE }; Object[] row = new Object[want.length];
        for (int i = 0; i < want.length; i++) row[i] = OpenableColumns.DISPLAY_NAME.equals(want[i]) ? "pickleball.png" : OpenableColumns.SIZE.equals(want[i]) ? (Object) file().length() : null;
        MatrixCursor c = new MatrixCursor(want, 1); c.addRow(row); return c;
    }
    @Override public Uri insert(Uri u, ContentValues v) { return null; }
    @Override public int delete(Uri u, String s, String[] a) { return 0; }
    @Override public int update(Uri u, ContentValues v, String s, String[] a) { return 0; }
}
