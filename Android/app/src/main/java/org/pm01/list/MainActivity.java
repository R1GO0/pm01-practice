package org.pm01.list;

import android.app.Activity;
import android.os.Bundle;
import android.widget.*;
import java.util.ArrayList;
import java.math.BigDecimal;

public class MainActivity extends Activity {
    private final ArrayList<String> items = new ArrayList<>();
    private EditText number;

    @Override
    protected void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.activity_main);
        number = findViewById(R.id.number);
        ListView list = findViewById(R.id.list);
        if (state != null && state.getStringArrayList("items") != null)
            items.addAll(state.getStringArrayList("items"));

        ArrayAdapter<String> adapter = new ArrayAdapter<>(this, R.layout.item, items);
        list.setAdapter(adapter);

        findViewById(R.id.twice).setOnClickListener(v -> {
            BigDecimal x = readNumber();
            if (x != null)
                number.setText(x.multiply(BigDecimal.valueOf(2)).stripTrailingZeros().toPlainString());
        });
        findViewById(R.id.add).setOnClickListener(v -> {
            if (readNumber() != null) adapter.add(number.getText().toString());
        });
        findViewById(R.id.clear).setOnClickListener(v -> adapter.clear());
    }

    private BigDecimal readNumber() {
        try {
            return new BigDecimal(number.getText().toString().replace(',', '.'));
        } catch (NumberFormatException e) {
            number.setError("Введите число");
            return null;
        }
    }

    @Override
    protected void onSaveInstanceState(Bundle state) {
        state.putStringArrayList("items", items);
        super.onSaveInstanceState(state);
    }
}
