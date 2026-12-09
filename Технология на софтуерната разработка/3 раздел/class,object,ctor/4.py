# Задача 4: тест на модула point_module (moduleTestPoint)
from point_module import Point


def add_points(p1, p2):
    return Point(p1.x + p2.x, p1.y + p2.y)


def sub_points(p1, p2):
    return Point(p1.x - p2.x, p1.y - p2.y)


def calc_distance(p1, p2):
    dx = p1.x - p2.x
    dy = p1.y - p2.y
    return (dx * dx + dy * dy) ** 0.5


p1 = Point(1, 2)
p2 = Point(4, 6)

p_sum = add_points(p1, p2)
p_sub = sub_points(p1, p2)

print(f"Точка 1: {p1}, Точка 2: {p2}")
print(f"Сума: {p_sum}")
print(f"Разлика: {p_sub}")
print(f"Разстояние (функция): {calc_distance(p1, p2):.4f}")
print(f"Разстояние (статичен метод): {Point.distance(p1, p2):.4f}")
print(f"Брой създадени точки: {Point.get_count()}")
