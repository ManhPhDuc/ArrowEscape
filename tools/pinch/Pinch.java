import android.graphics.Point;
import com.android.uiautomator.core.UiObject;
import com.android.uiautomator.core.UiSelector;
import com.android.uiautomator.testrunner.UiAutomatorTestCase;

/** Two real fingers through the system's own input injection, which adb input cannot do. */
public class Pinch extends UiAutomatorTestCase {
    private static final int STEPS = 40;

    public void testZoomIn() throws Exception {
        board().performTwoPointerGesture(new Point(320, 800), new Point(400, 800), new Point(120, 800), new Point(600, 800), STEPS);
    }

    public void testZoomOut() throws Exception {
        board().performTwoPointerGesture(new Point(120, 800), new Point(600, 800), new Point(320, 800), new Point(400, 800), STEPS);
    }

    private static UiObject board() {
        return new UiObject(new UiSelector().packageName("com.manhphduc.arrowescape"));
    }
}
