import 'dart:math';
import 'package:flutter/widgets.dart' show StringCharacters;

class Exercise {
  final String title, hint, example;
  const Exercise(this.title, this.hint, this.example);
}

const exercises = [
  Exercise(
      'Две стороны и угол',
      'Введите a, b и угол между ними в градусах. Третью сторону найдём по теореме косинусов.',
      '3 4 90'),
  Exercise(
      'Сторона и два угла',
      'Введите c и два прилежащих угла в градусах. Для остальных сторон нужна теорема синусов.',
      '6 60 60'),
  Exercise(
      'Среднее кратных',
      'Первое число — делитель k, затем элементы массива. Разделяйте числа пробелами.',
      '3 3 4 6 8 12'),
  Exercise(
      'Цилиндры',
      'Вставьте содержимое файла. Каждая строка задаёт радиус и высоту через пробел.',
      '2 3\n1,5 4'),
  Exercise(
      'Строки',
      'Сравните обратный порядок и первые вхождения символов. Регистр важен.',
      'банан'),
  Exercise(
      'Формула Герона',
      'Введите три стороны. Сначала проверим каждое неравенство треугольника.',
      '3,2 6 4,8'),
  Exercise(
      'Кусочная функция',
      'Введите x от −10 до 10. Попробуйте поменять знак и проверьте отдельно ноль.',
      '-1,5'),
  Exercise(
      'Логарифм рядом',
      'Введите x ≥ 1 и точность от 0 до 1 без границ. Сравните результат со встроенным логарифмом.',
      '1,7 0,001'),
];

String fmt(num value) => value
    .toStringAsFixed(8)
    .replaceFirst(RegExp(r'\.?0+$'), '')
    .replaceAll('.', ',');
void require(bool ok, String message) {
  if (!ok) throw FormatException(message);
}

List<double> numbers(String raw, int count) {
  final parts = raw.trim().split(RegExp(r'\s+'));
  require(parts.length == count, 'Введите чисел через пробел — $count');
  return parts.map((s) {
    final x = double.tryParse(s.replaceAll(',', '.'));
    if (x == null || !x.isFinite)
      throw const FormatException('Проверьте запись числа');
    return x;
  }).toList();
}

String solve(int id, String input) {
  if (id == 4) {
    final chars = input.characters;
    return 'Обратно → ${chars.toList().reversed.join()}\nБез повторов → ${chars.toSet().join()}';
  }
  require(input.trim().isNotEmpty, 'Заполните поле');
  switch (id) {
    case 0:
      final [a, b, g] = numbers(input, 3);
      require(a > 0 && b > 0 && g > 0 && g < 180,
          'Нужны положительные стороны и угол между 0° и 180°');
      final rad = g * pi / 180;
      final c = sqrt(a * a + b * b - 2 * a * b * cos(rad));
      return 'S = ${fmt(a * b * sin(rad) / 2)}\nP = ${fmt(a + b + c)}';
    case 1:
      final [c, alpha, beta] = numbers(input, 3);
      require(c > 0 && alpha > 0 && beta > 0 && alpha + beta < 180,
          'Проверьте сторону и сумму углов');
      final g = (180 - alpha - beta) * pi / 180;
      final a = c * sin(alpha * pi / 180) / sin(g);
      final b = c * sin(beta * pi / 180) / sin(g);
      return 'S = ${fmt(a * b * sin(g) / 2)}\nP = ${fmt(a + b + c)}';
    case 2:
      final values = input.trim().split(RegExp(r'\s+')).map((s) {
        final n = int.tryParse(s);
        if (n == null || n < -2147483648 || n > 2147483647)
          throw const FormatException('Нужны целые числа int32');
        return n;
      }).toList();
      final k = values.first;
      require(k != 0, 'Делитель не может быть нулём');
      final selected = values.skip(1).where((v) => v % k == 0).toList();
      if (selected.isEmpty) return 'Нет кратных. По условию вернём 0';
      final sum = selected.reduce((a, b) => a + b);
      return 'Кратные → ${selected.join(' ')}\n$sum / ${selected.length} = ${fmt(sum / selected.length)}';
    case 3:
      final output = <String>[];
      for (final line in input.trim().split('\n')) {
        final n = output.length + 1;
        try {
          final [r, h] = numbers(line, 2);
          require(r > 0 && h > 0, 'Радиус и высота должны быть положительными');
          final area = pi * r * r;
          output.add(
              '$n. S осн. = ${fmt(area)}\nS бок. = ${fmt(2 * pi * r * h)}\nV = ${fmt(area * h)}');
        } on FormatException catch (e) {
          output.add('$n. ${e.message}');
        }
      }
      return output.join('\n\n');
    case 5:
      final [a, b, c] = numbers(input, 3);
      require(a > 0 && b > 0 && c > 0, 'Все стороны должны быть больше нуля');
      require(
          a + b > c && a + c > b && b + c > a, 'Треугольник нельзя построить');
      final p = (a + b + c) / 2;
      return 'p = ${fmt(p)}\nS = ${fmt(sqrt(p * (p - a) * (p - b) * (p - c)))}';
    case 6:
      final x = numbers(input, 1).first;
      require(
          x >= -10 && x <= 10, 'Функция не определена за пределами [−10, 10]');
      final value = x > 0
          ? x * x - 1
          : x == 0
              ? 1
              : x / sqrt(x * x + 1);
      return 'F(x) = ${fmt(value)}';
    case 7:
      final [x, eps] = numbers(input, 2);
      require(x >= 1 && eps > 0 && eps < 1, 'Нужны x ≥ 1 и 0 < eps < 1');
      double y = x, factor = 1;
      while (y > 1.8) {
        y = sqrt(y);
        factor *= 2;
      }
      final t = y - 1;
      double term = factor * t, sum = term;
      for (int k = 1; k < 5000000; k++) {
        final next = -term * t * k / (k + 1);
        sum += next;
        if ((next - term).abs() < eps)
          return 'Сумма = ${fmt(sum)}\nln(x) = ${fmt(log(x))}\nЧленов ряда = ${k + 1}';
        term = next;
      }
      throw const FormatException('Задайте большее значение eps');
    default:
      throw ArgumentError.value(id);
  }
}
