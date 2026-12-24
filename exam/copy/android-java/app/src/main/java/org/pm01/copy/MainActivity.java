package org.pm01.copy;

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

    public void onAdd(View view) { first.append("*"); }
    public void onCopy(View view) { second.setText(first.getText()); }
}
