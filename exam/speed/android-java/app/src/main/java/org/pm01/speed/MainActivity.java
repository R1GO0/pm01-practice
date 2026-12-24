package org.pm01.speed;

import android.app.Activity;
import android.os.Bundle;
import android.view.View;
import android.widget.*;
import java.math.BigDecimal;

public class MainActivity extends Activity {
    private EditText input;
    private ArrayAdapter<String> adapter;
    private ListView list;
    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.activity_main);
        input = findViewById(R.id.value);
        list = findViewById(R.id.items);
        adapter = new ArrayAdapter<>(this, android.R.layout.simple_list_item_1);
        list.setAdapter(adapter);
    }

    public void calculate(View view) {
        String raw = input.getText().toString().trim().replace(',', '.');
        if (!raw.matches("[0-9]+(\\.[0-9]+)?")) {
            input.setError("Введите скорость, например 2,5");
            return;
        }
        BigDecimal v = new BigDecimal(raw);
        String kmh = v.multiply(new BigDecimal("3.6")).stripTrailingZeros().toPlainString();
        adapter.add(raw + " м/с = " + kmh + " км/ч");
        list.setSelection(adapter.getCount() - 1);
        input.selectAll();
    }

    public void clear(View view) { adapter.clear(); }
}
