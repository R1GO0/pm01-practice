package org.pm01.calc;

import android.app.Activity;
import android.os.Bundle;
import android.view.View;
import android.widget.*;
import java.math.BigDecimal;

public class MainActivity extends Activity {
    private EditText a, b;
    private TextView result;
    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.activity_main);
        a = findViewById(R.id.a);
        b = findViewById(R.id.b);
        result = findViewById(R.id.result);
    }

    public void calculate(View view) {
        String op = ((Button) view).getText().toString();
        try {
            long x = Long.parseLong(a.getText().toString().trim());
            long y = Long.parseLong(b.getText().toString().trim());
            if (x < -1000000 || x > 1000000 || y < -1000000 || y > 1000000)
                throw new NumberFormatException();
            android.util.Log.d("PM01", "Операция " + op);
            String value;
            switch (op) {
                case "+": value = Long.toString(x + y); break;
                case "-": value = Long.toString(x - y); break;
                case "*": value = Long.toString(x * y); break;
                default:
                    if (y == 0) { result.setText("Делить на ноль нельзя"); return; }
                    value = BigDecimal.valueOf(x).divide(BigDecimal.valueOf(y), 8,
                            java.math.RoundingMode.HALF_UP).stripTrailingZeros().toPlainString();
            }
            result.setText(x + " " + op + " " + y + " = " + value);
        } catch (NumberFormatException e) {
            result.setText("Введите целые числа от −1 000 000 до 1 000 000");
        }
    }
}
