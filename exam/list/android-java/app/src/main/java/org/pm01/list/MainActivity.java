package org.pm01.list;

import android.app.Activity;
import android.os.Bundle;
import android.view.View;
import android.widget.*;
import java.math.BigDecimal;

public class MainActivity extends Activity {
    private EditText input;
    private ArrayAdapter<String> adapter;
    private ListView list;
    private final java.util.List<String> values = new java.util.ArrayList<>();
    private int selected = -1;
    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.activity_main);
        input = findViewById(R.id.value);
        list = findViewById(R.id.items);
        values.add("first");
        values.add("second");
        adapter = new ArrayAdapter<>(this, R.layout.item, values);
        list.setAdapter(adapter);
        select(-1);
        list.setOnItemClickListener(new AdapterView.OnItemClickListener() {
            @Override public void onItemClick(AdapterView<?> parent, View view, int position, long id) {
                select(position);
            }
        });
    }

    private void select(int position) {
        selected = position;
        boolean active = selected >= 0;
        findViewById(R.id.edit).setEnabled(active);
        findViewById(R.id.delete).setEnabled(active);
        input.setText(active ? values.get(selected) : "");
        if (active) list.setItemChecked(position, true);
        else list.clearChoices();
        list.requestLayout();
        adapter.notifyDataSetChanged();
    }

    private String read() {
        String s = input.getText().toString().trim();
        if (s.isEmpty()) input.setError("Введите строку");
        return s;
    }

    public void add(View view) {
        String s = read();
        if (s.isEmpty()) return;
        values.add(s);
        select(-1);
        list.setSelection(values.size() - 1);
    }

    public void edit(View view) {
        if (selected < 0) return;
        String s = read();
        if (s.isEmpty()) return;
        values.set(selected, s);
        select(selected);
    }

    public void delete(View view) {
        if (selected >= 0) values.remove(selected);
        select(-1);
    }

    public void clear(View view) {
        values.clear();
        select(-1);
    }
}

