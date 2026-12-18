package com.android.uiautomator.core;

import android.graphics.Point;

/** Compile-time stand-in. The device supplies the real class. */
public class UiObject {
    public UiObject(UiSelector selector) {
    }

    public boolean performTwoPointerGesture(Point start1, Point start2, Point end1, Point end2, int steps) {
        return false;
    }
}
