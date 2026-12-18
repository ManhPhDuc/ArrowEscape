package android.test;

import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;

/** The UI Automator runner on recent Android looks for this annotation, which the system no longer ships. */
@Retention(RetentionPolicy.RUNTIME)
public @interface RepetitiveTest {
    int numIterations();
}
