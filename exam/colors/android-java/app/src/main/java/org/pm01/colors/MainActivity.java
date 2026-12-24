package org.pm01.colors;

import android.app.Activity;
import android.os.Bundle;
import android.view.View;
import android.widget.*;
import java.math.BigDecimal;

public class MainActivity extends Activity {
    private TextView first, second;
    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.activity_main);
        first = findViewById(R.id.first);
        second = findViewById(R.id.second);
    }

    private int background(View view) {
        String name = view.getTag().toString();
        if (name.equals("yellow")) return getColor(R.color.yellow);
        if (name.equals("red")) return getColor(R.color.red);
        if (name.equals("blue")) return getColor(R.color.blue);
        return getColor(R.color.black);
    }

    public void paintText(View view) {
        for (TextView label : new TextView[]{first, second}) {
            label.setBackgroundColor(background(view));
            label.setTextColor(((Button) view).getCurrentTextColor());
        }
    }

    public void paintPage(View view) {
        findViewById(R.id.page).setBackgroundColor(background(view));
    }
}
