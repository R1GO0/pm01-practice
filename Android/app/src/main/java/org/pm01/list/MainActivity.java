package org.pm01.list;

import android.app.Activity;
import android.os.Bundle;
import android.widget.*;
import java.util.ArrayList;

public class MainActivity extends Activity {
    private EditText text, count;
    private ArrayAdapter<String> adapter;
    private final ArrayList<String> items = new ArrayList<>();
    private int theme;

    @Override
    protected void onCreate(Bundle state) {
        super.onCreate(state);  // Восстанавливаем стандартное состояние экрана.
        setContentView(R.layout.activity_main);  // Загружаем разметку.
        text = findViewById(R.id.text);
        count = findViewById(R.id.count);
        ListView list = findViewById(R.id.list);
        if (state != null) {
            items.addAll(state.getStringArrayList("items"));  // Возвращаем список после поворота экрана.
            theme = state.getInt("theme");
        }
        adapter = new ArrayAdapter<>(this, R.layout.item, items);  // Адаптер связывает данные с разметкой строки.
        list.setAdapter(adapter);
        findViewById(R.id.angle).setOnClickListener(v -> add("<>"));  // Передаём выбранную пару скобок.
        findViewById(R.id.round).setOnClickListener(v -> add("()"));
        findViewById(R.id.square).setOnClickListener(v -> add("[]"));
        findViewById(R.id.curly).setOnClickListener(v -> add("{}"));
        findViewById(R.id.clear).setOnClickListener(v -> adapter.clear());  // Очищаем только список.
        findViewById(R.id.first).setOnClickListener(v -> applyTheme(1));
        findViewById(R.id.second).setOnClickListener(v -> applyTheme(2));
        if (theme != 0) applyTheme(theme);
    }

    private void add(String pair) {
        String word = text.getText().toString();
        int n;
        try {
            n = Integer.parseInt(count.getText().toString());  // Читаем количество повторений.
        } catch (NumberFormatException e) {
            count.setError("Введите целое число");
            return;
        }
        if (word.isEmpty()) {
            text.setError("Введите текст");
            return;
        }
        if (n < 0 || (long)n * word.length() > 100000) {  // Ограничиваем длину, чтобы не переполнить память.
            count.setError("Нужно от 0 до 100000 символов в результате");
            return;
        }
        StringBuilder line = new StringBuilder();
        line.append(pair.charAt(0));  // Открывающая скобка.
        for (int i = 0; i < n; i++) line.append(word);  // Повторяем исходный текст.
        line.append(pair.charAt(1));  // Закрывающая скобка.
        adapter.add(line.toString());  // Добавляем одну готовую строку.
    }

    private void applyTheme(int id) {
        theme = id;
        int fg = getColor(id == 1 ? R.color.ink1 : R.color.ink2);  // Цвет текста берём из ресурсов кнопки.
        int bg = getColor(id == 1 ? R.color.bg1 : R.color.bg2);
        for (EditText field : new EditText[]{text, count}) {  // Меняем оформление обоих полей.
            field.setTextColor(fg);
            field.setHintTextColor(fg);
            field.setBackgroundColor(bg);
        }
    }

    @Override
    protected void onSaveInstanceState(Bundle state) {
        state.putStringArrayList("items", items);
        state.putInt("theme", theme);
        super.onSaveInstanceState(state);
    }
}
