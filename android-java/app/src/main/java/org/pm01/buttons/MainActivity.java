package org.pm01.buttons;

import android.app.Activity;
import android.os.Bundle;
import android.view.View;
import android.widget.*;
import java.math.BigDecimal;

public class MainActivity extends Activity implements View.OnClickListener {

    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.activity_main);
        for (int id : new int[]{R.id.b1, R.id.b2, R.id.b3, R.id.b4})
            findViewById(id).setOnClickListener(this);
    }

    @Override public void onClick(View view) {
        ((Button) view).setText(R.string.stars);
    }
}
