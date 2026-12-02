import triangle_utils as tu

a = 5.0
b = 6.0
c = 7.0

print("--- Проверка на триъгълник със страни 5, 6, 7 ---")
if tu.is_valid_triangle(a, b, c):
    print("Вид: " + tu.triangle_type(a, b, c))
    print("Обиколка: " + str(tu.perimeter(a, b, c)))
    print(f"Лице (Херонова формула): {tu.area_heron(a, b, c):.2f}")
    print(f"Лице (страна 5 и височина h=4.2): {tu.area_base_height(5, 4.2):.2f}")
else:
    print("Не съществува такъв триъгълник!")
