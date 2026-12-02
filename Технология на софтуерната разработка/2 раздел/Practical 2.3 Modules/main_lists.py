from list_utils import intersection, union, difference, reverse_list, build_int_list

list_A = [1, 2, 3, 4, 5, 2, 3]
list_B = [4, 5, 6, 7, 8, 4]

print("Списък A:", list_A)
print("Списък B:", list_B)
print("Сечение (общи елементи):", intersection(list_A, list_B))
print("Обединение (уникални елементи):", union(list_A, list_B))
print("Разлика (A - B):", difference(list_A, list_B))
print("Обърнат списък A:", reverse_list(list_A))

print()
my_list = build_int_list(3)
print("Въведен списък:", my_list)
