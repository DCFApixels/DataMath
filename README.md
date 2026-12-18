![DataMath](https://user-images.githubusercontent.com/99481254/229620718-0b1a6ab5-3b03-430c-a51c-49167ed56a24.png)

# DataMath

Векторная математика на C# для игр. Векторные типы и перестановки компонент напоминают HLSL, а функции собраны в статическом классе `DM`. Библиотеку можно использовать в Unity и в обычном .NET без сторонних пакетов.

```csharp
using System;
using DCFApixels.DataMath;
using static DCFApixels.DataMath.DM;

float3 position = new float3(4, 0, 2);
float3 target = new float3(7, 0, 6);
float3 direction = NormalizeSafe(target - position);
float2 onMap = direction.xz;                   // (0.6, 0.8)
float3 next = MoveTowards(position, target, 2f);
bool inside = All(next >= 0f) && All(next < 10f);
```

## Подключение

- **Unity 6000.0 и новее.** В Package Manager выберите установку из Git URL и укажите `https://github.com/DCFApixels/DataMath.git#dev` для ветки разработки. Для локальной разработки можно положить один клон в `Assets/DataMath`. Не подключайте обе копии одновременно.
- **Своя сборка Unity.** Добавьте ссылку на `DCFApixels.DataMath` в её `.asmdef`. Разрешение на unsafe-код уже задано для самой библиотеки.
- **Обычный .NET.** Подключите [DataMath.csproj](DataMath.csproj) через ProjectReference. Целевые платформы — .NET Standard 2.1 и .NET 8. Исходники используют C# 9.
- **Воспроизводимые сборки.** Для проекта, которому нужен неизменный API, закрепите ревизию Git вместо плавающей ветки. В разработке API ещё меняется.

## Векторы и маски

Доступны `bool`, `int`, `uint`, `float` и `double` в размерностях 2–4. Сравнение векторов даёт покомпонентную маску. Используйте `All` и `Any` для свёртки, а `Select` для выбора компонент. Метод `Equals` сравнивает значения целиком и согласован с `GetHashCode`.

```csharp
var v = new float3(1f, -2f, 3f);
v.xy = v.yx;                                 // (-2, 1, 3)
float3 nonNegative = Select(float3.zero, v, v > 0f); // (0, 1, 3)

if (SwizzleUtility.TryParse("z_yx", out var order))
{
    float4 result = new float4(v, order);      // (3, 0, 1, -2)
}
```

Для фиксированного порядка используйте свойства вроде `v.xzy`. Для динамического порядка `TryParse` принимает от одного до четырёх символов `xyzw`, `rgba` и `_` без учёта регистра. Подчёркивание и отсутствующая ось дают ноль.

Числовые векторы, булевы векторы, цвета и `quat` читают компоненты из `ReadOnlySpan<T>`. `TryCopyTo` не изменяет короткий буфер. Прямой `foreach` по вектору использует перечислитель-структуру.

```csharp
Span<float> buffer = stackalloc float[4];
var rotation = FromEulerDegrees(0f, 90f, 0f);
rotation.CopyTo(buffer);                     // x, y, z, w
var copy = new quat(buffer);
```

## Матрицы

Размер указывается как число строк × число столбцов. Доступны все 45 сочетаний от 2×2 до 4×4 для `bool`, `int`, `uint`, `float` и `double`. Скалярный конструктор заполняет все ячейки одним значением. У каждого типа есть `zero`, у квадратных также `identity`.

```csharp
var a = new float2x3(
    1, 2, 3,
    4, 5, 6);
var b = new float3x2(
    7,  8,
    9, 10,
   11, 12);

float2x2 product = Mul(a, b);                // (58, 64) и (139, 154)
float2x3 squares = a * a;                    // поэлементное произведение
float2 result = Mul(a, new float3(1, 0, 1)); // (4, 10)
float3x2 transposed = Transpose(a);
float2x3 positive = Select(float2x3.zero, a, a > 0f);
```

- Поля `c0`, `c1` и далее хранят **столбцы**. Конструктор из векторов тоже принимает столбцы. Для строк используйте `FromRows`. Выражение `a[1]` возвращает второй столбец по значению. Для записи одной ячейки равнозначны `a[0, 1]`, `a.m01` и `a.c1.x`. Для замены целого ряда есть `SetRow` и `SetColumn`.
- Конструктор из отдельных чисел, `ReadOnlySpan<T>`, `CopyTo` и `TryCopyTo` используют порядок **по строкам**. Это относится к обмену данными, в памяти поля идут по столбцам.
- `Mul` поддерживает числовые матрицы совместимых размеров и векторы с обеих сторон. Арифметические операторы работают поэлементно, сравнения возвращают булевы матрицы. Для проверки масок есть `All` и `Any`.
- Для квадратных `float` и `double` доступны `Determinant`, `TryInverse` и `Inverse`. Для нечислового или бесконечного входа, численно вырожденной матрицы и переполнения `TryInverse` возвращает `false` и нулевой результат, `Inverse` выбрасывает `InvalidOperationException`.

### Строки, диагональ и подматрицы

Для чтения и записи строк доступны `r0`, `r1` и далее. Свойство `diagonal` содержит главную диагональ длиной в меньшую из двух размерностей. Строки и подматрицы возвращаются по значению. Меняйте их присваиванием свойства целиком.

```csharp
var frame = float4x4.identity;
frame.translation = new float3(3, 4, 5);
frame.upper3x3 = float3x3.RotateY(PI * 0.5f);
float4 top = frame.r0;
frame.r0 = top * 2f;
float3 offset = frame.c3.xyz;
```

- У числовых 2×3 и 3×3 свойство `translation` использует первые две координаты последнего столбца для 2D. У 3×4 и 4×4 оно содержит перенос в 3D. В однородных матрицах последняя координата сохраняется.
- У 3×4, 4×3 и 4×4 `upper3x3` меняет только верхний левый блок. Компоненты столбцов можно переставлять обычными векторными свойствами.

### Линейная алгебра

```csharp
var coefficients = new double2x2(0, 2, 3, 4);
var rhs = new double2(4, 11);
if (TrySolve(coefficients, rhs, out var solution))
{
    // solution = (1, 2)
    double2 residual = Mul(coefficients, solution) - rhs;
}
```

| Операция | Поведение |
| --- | --- |
| `Diagonal(m)`, `Diagonal(v)` | Извлекают диагональ и создают квадратную матрицу из вектора соответственно. |
| `Trace(m)`, `OuterProduct(a, b)` | Сумма диагонали квадратной матрицы и внешнее произведение векторов. У результата столько строк, сколько компонент у `a`, и столько столбцов, сколько у `b`. |
| `Adjugate(m)` | Присоединённая матрица, определённая и для вырожденных матриц. |
| `TrySolve(m, rhs, out x)` | Решает `m · x = rhs` с выбором ведущей строки. При вырожденности, нечисловых или бесконечных входах и переполнении возвращает `false` и нулевой вектор. |
| `Orthonormalize(m)`, `TryOrthonormalize(m, out q)` | Обрабатывают столбцы по порядку, когда строк не меньше, чем столбцов. Для зависимых или неконечных столбцов первая функция выбрасывает `InvalidOperationException`, вторая возвращает `false` и нулевую матрицу. |
| `IsFinite(m)`, `Approximately(a, b, tolerance)` | Возвращают одно значение `bool` для всей матрицы. Сравнение проверяет каждую ячейку с абсолютным допуском, включая границу. |
| `IsIdentity(m)`, `IsOrthogonal(m)` | Проверяют близость к единичной матрице у `m` и у `Transpose(m) · m`. Ортогональная матрица может содержать отражение. |

Решение систем и присоединённая матрица доступны для квадратных `float` и `double` размеров 2–4. Ортонормализация и проверки с допуском работают с `float` и `double`. Допуски по умолчанию равны `1e-5f` и `1e-12` соответственно. Для целых и булевых матриц `IsIdentity` использует точное равенство.

### Преобразования координат

```csharp
var rotationMatrix = new float3x3(FromEulerDegrees(0, 90, 0));
var localToWorld = float4x4.TRS(new float3(2, 0, 1), new quat(rotationMatrix), float3.one);
float3 world = TransformPoint(localToWorld, float3.forward);
float3 vector = TransformVector(localToWorld, float3.forward);
if (TryInverse(localToWorld, out var worldToLocal))
{
    float3 local = TransformPoint(worldToLocal, world);
}
```

Для 2D есть `float2x2.Rotate` и `float2x3.TRS` с углом в радианах. Для 3D подходят `float3x4.TRS` и `float4x4.TRS`. Сначала применяется масштаб, затем вращение и перенос. `TransformVector` пропускает перенос. Для деления на однородную координату используйте `TryProjectPoint`. При композиции `Mul(parent, child)` к точке первым применяется `child`. Между `float4x4` и Unity `Matrix4x4` предусмотрены явные приведения типов.

Для отдельных преобразований есть `Translate`, `Scale`, `RotateX/Y/Z`, `AxisAngle` и `Euler`. Углы задаются в радианах. Метод `Euler` принимает любой из шести порядков `AxisOrder`, по умолчанию `ZXY`. В `AxisAngle` ось нормализуется, при нулевой оси или неконечных входах возвращается единичная матрица.

```csharp
var transform = float4x4.TRS(new float3(3, 1, 0),
    float3x3.Euler(new float3(0, PI / 4, 0)), new float3(-2, 3, 1));
bool decomposed = TryDecomposeTRS(transform, out var shift, out var turn, out var stretch);
float3 normal = NormalizeSafe(TransformNormal(transform, float3.up));
```

- `TryDecomposeTRS` для 2×3 возвращает угол в радианах, для 3×4 и 4×4 — вращение `quat` у `float` и `double3x3` у `double`. При отражении знак помещается в масштаб X. Из-за неоднозначности разложения знаки отдельных осей могут отличаться от исходных. Проверяйте результат повторным вызовом `TRS`.
- Нулевой масштаб, нечисловые и бесконечные значения, перспектива и сдвиг осей сверх допуска дают `false`. Для 4×4 последняя строка должна быть ровно `(0, 0, 0, 1)`. Допуск ограничивает модуль косинуса между осями.
- `FastInverse` предполагает ортонормальную линейную часть и пропускает проверку. Для произвольного масштаба используйте `TryInverse`. `TransformNormal` применяет обратную транспонированную линейную часть, сохраняя полученную длину. Для вырожденной матрицы используйте `TryTransformNormal`.

### Камера и проекции

```csharp
var eye = new float3(0, 1, -5);
var target = new float3(0, 1, 0);
var view = float4x4.LookAt(eye, target, float3.up);
var projection = float4x4.Perspective(PI / 3, 16f / 9f, 0.1f, 100f);
bool projected = TryProjectPoint(Mul(projection, view), target, out var ndc);
```

`LookRotation(forward, up)` ориентирует локальную ось +Z вдоль направления. `LookAt(eye, target, up)` переводит из мировых координат в пространство камеры. Направление взгляда и вектор вверх должны быть ненулевыми и непараллельными.

Для `float4x4` и `double4x4` доступны `Perspective`, `Orthographic` и варианты `PerspectiveOffCenter`, `OrthographicOffCenter` с явными границами. В перспективе задайте вертикальный угол обзора в радианах и отношение ширины к высоте. Расстояния до плоскостей должны удовлетворять `0 < near < far`. Ортографическая проекция допускает отрицательный `near`.

У `LookAt` и проекции должен совпадать `Handedness`. По умолчанию `Left` направляет камеру вдоль +Z, `Right` — вдоль −Z. Параметр `DepthRange` независимо задаёт глубину после деления на W — `ZeroToOne` для [0, 1] по умолчанию или `NegativeOneToOne` для [−1, 1]. Успех `TryProjectPoint` означает конечные координаты после деления. Видимость точки нужно проверять отдельно.

### Размер, заданный во время выполнения

`MatrixView<T>` — это `ref struct` поверх предоставленного `Span<T>`. Копии представления работают с тем же буфером. Допустимы любые положительные размеры, помещающиеся в буфер. Данные идут по строкам. Для больших матриц используйте заранее выделенный массив вместо `stackalloc`.

```csharp
var left = new MatrixView<float>(stackalloc float[35], 5, 7);
var right = new MatrixView<float>(stackalloc float[42], 7, 6);
var output = new MatrixView<float>(stackalloc float[30], 5, 6);
left.Values.Fill(2f);
right.Values.Fill(3f);
Mul(left, right, output);                    // каждая ячейка равна 42
```

`Transpose(input, output)` работает для любого `unmanaged` типа. `Mul(left, right, output)` поддерживает четыре числовых типа фиксированных матриц. В обоих случаях выход должен иметь подходящий размер и не пересекаться с входами. Ошибки проверяются до записи.

[Генератор](CodeGen~/README.md) нужен только для разработки библиотеки. Исходники матриц включены в репозиторий.

## Диапазоны и отрезки

| Тип | Что хранят поля | Применение |
| --- | --- | --- |
| `line1` … `line4`, `intline1` … `intline4` | Две точки `a` и `b` | Диапазоны, интерполяция между точками |
| `ray1` … `ray4`, `intray1` … `intray4` | Начало `src` и смещение `dir` | Позиция и смещение до второй точки |

`dir` может иметь произвольную длину. `GetPoint(segment, t)` использует параметр отрезка, поэтому `t = 1` даёт вторую точку. `Contains` проверяет конечный отрезок. Допуск задаётся в единицах координат.

```csharp
var decreasing = new line1(8f, 2f);
float sample = Lerp(decreasing, 0.25f);       // 6.5
float bounded = Clamp(10f, decreasing);       // 8
bool ok = TryIntersection(decreasing, new line1(6f, 10f), out var common);
// ok == true, common = [6, 8]
```

`Lerp` и `UnLerp` учитывают направление. `Clamp`, `Repeat` и `PingPong` для интервалов работают по упорядоченным границам. Для совпадающих концов `UnLerp` возвращает ноль. `TryIntersection` для `line1` и `intline1` считает касание пересечением, а для непересекающихся интервалов возвращает `false` и `default`.

## Повороты и сетки

- `FromEuler`, `ToEuler`, `FromAxisAngle`, `ToAxisAngle` и `AngleRad` используют радианы. `FromEulerDegrees`, `ToEulerDegrees`, `Angle(quat, quat)` и `RotateTowards` используют градусы. Порядок Эйлера по умолчанию — ZXY.
- Для вырожденных входов есть `NormalizeSafe`, `InverseSafe` и `LookRotationSafe`. Для кватернионов стандартное резервное значение — `quat.Identity`.
- В `DMGrid` первая ось в `AxisOrder` меняется быстрее остальных. В 4D доступны все 24 перестановки. Размеры должны быть положительными, линейный индекс должен помещаться в `int`. Проверьте `Contains` или `IsIndexValid` перед преобразованием внешних данных.
- `AAEuler` поворачивает ячейки на кратные 90° в порядке Z, Y, X. Для обратного преобразования используйте `InverseRotatePoint` с исходными размерами. Оператор `!` только меняет знаки отдельных углов.

```csharp
int3 size = new int3(2, 3, 5);
int3 cell = new int3(1, 0, 4);
var turn = new AAEuler(new float3(0, 0, 90));
int3 rotated = turn.RotatePoint(cell, size);
int index = DMGrid.ToIndex(rotated, turn.RotateSize(size));
int3 original = turn.InverseRotatePoint(rotated, size);
```

## Генераторы

`XorRandom` даёт псевдослучайные значения. Для равномерного покрытия пространства точками есть `QuasiRandom` и `SobolRandom`. Это изменяемые структуры. Передавайте генератор по `ref`, чтобы сохранять его состояние между вызовами без упаковки.

```csharp
static int Roll<T>(ref T rng) where T : struct, IRandom
{
    return rng.NextInt(1, 7);
}

var rng = new XorRandom(42u);
int die = Roll(ref rng);
```

Для двух конечных границ используется полуинтервал от меньшей включительно до большей исключительно. При совпадении границ результат равен границе, состояние продвигается. Нулевой `XorRandom` начинает работу с фиксированного ненулевого состояния.

`GetRandomWeighted` принимает нормализованную выборку. Неположительные и неконечные веса пропускаются, значение 1 выбирает последний положительный вес. При отсутствии подходящих весов используется равномерный выбор из непустой коллекции.

## Цвета и инспектор

`color` хранит RGBA в четырёх `float`, `color32` — в четырёх байтах, `colorhsv` — тон, насыщенность, яркость и альфу. Тон циклический с периодом 1. `new color32(0xFF8000FFu)` и `ToRgba32()` используют порядок `0xRRGGBBAA`.

В Unity доступны преобразования к векторам, цветам и кватернионам движка. Для настройки инспектора подключите `DCFApixels.DataMath.DisplayAttributes`.

```csharp
[VectorField("xz")] public float3 position;
[ClampedRange(0, 100)] public line1 health;
[MinMaxRange] public intline1 damage;
[FromToRange] public ray1 movement;
[EulerField] public quat rotation;
```

## Переход со старой версии

- **Двоичные данные.** Размер `color32` уменьшился с 16 до 4 байт. Если старый буфер записан копированием памяти, прочитайте первые четыре байта каждой старой записи с шагом 16. Для обычных сериализованных полей Unity имена каналов сохранены.
- **Цвета.** Конструктор `color32(r, g, b)` даёт альфу 255. Преобразование к байтам ограничивает каналы и округляет их. В `colorhsv` оси XYZW соответствуют HSVA.
- **Повторяемость.** Изменились хеши векторов и ограниченные выборки `long` и `ulong` у квазислучайных генераторов. Не используйте хеш как постоянный идентификатор. Для воспроизведения старых записей сохраняйте ревизию библиотеки вместе с начальным состоянием.
- **Целые числа.** Квадрат длины целочисленного диапазона по-прежнему имеет тип `int`. Для больших координат приводите компоненты к `double` до вычисления разностей и квадратов. `DMGrid.LinearSize` проверяет переполнение. Сохранено написание `LineralSize` для старого кода.
- **Индексаторы.** Допустимы индексы от нуля до `Count - 1`. Включённый вручную символ `DCFADATAMATH_DISABLE_SANITIZE_CHECKS` может отключить проверку небезопасных индексаторов в Release. Оставляйте её включённой для внешних данных.

## Проверки

В [Tests~](Tests~/) находятся независимые наборы проверок. Папка исключена из обычного импорта Unity. Каждый файл `*Tests.cs` содержит статический метод `Run()`, возвращающий число пройденных проверок. При ошибке он бросает исключение с описанием случая.

В подключённом Unity Editor с Pipeline можно выполнить отдельный набор после компиляции проекта. Подставьте путь к проекту и уточните путь к файлу, если библиотека находится вне `Assets/DataMath`.

```powershell
unity command run_script --file "Assets/DataMath/Tests~/GridTests.cs" --entry GridTests.Run --project-path "<путь к проекту>" --format json
```

Для самостоятельного использования библиотеки вне игрового проекта предусмотрен [консольный тестовый проект .NET 8](Tests~/DataMath.Tests.csproj). Он запускает те же наборы без Unity-зависимых проверок.
