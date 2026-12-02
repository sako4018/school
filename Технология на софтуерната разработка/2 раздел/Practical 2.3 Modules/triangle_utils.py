from math import sqrt


def is_valid_triangle(a, b, c):
    return a + b > c and a + c > b and b + c > a


def triangle_type(a, b, c):
    if not is_valid_triangle(a, b, c):
        return "Невалиден триъгълник"
    if a == b and b == c:
        return "Равностранен"
    elif a == b or a == c or b == c:
        return "Равнобедрен"
    else:
        return "Разностранен"


def perimeter(a, b, c):
    if not is_valid_triangle(a, b, c):
        return 0
    return a + b + c


def area_heron(a, b, c):
    if not is_valid_triangle(a, b, c):
        return 0
    p = perimeter(a, b, c) / 2
    return sqrt(p * (p - a) * (p - b) * (p - c))


def area_base_height(a, h):
    return (a * h) / 2
