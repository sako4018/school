def intersection(l1, l2):
    # общи елементи, без дубликати
    result = []
    for x in l1:
        if x in l2 and x not in result:
            result.append(x)
    return result


def union(l1, l2):
    # всички уникални елементи от двата списъка
    result = []
    for x in l1:
        if x not in result:
            result.append(x)
    for x in l2:
        if x not in result:
            result.append(x)
    return result


def difference(l1, l2):
    # елементи, които са в l1, но не и в l2
    result = []
    for x in l1:
        if x not in l2 and x not in result:
            result.append(x)
    return result


def reverse_list(l):
    result = []
    for x in l:
        result.insert(0, x)
    return result


def build_int_list(count):
    result = []
    print("Моля, въведете " + str(count) + " цели числа:")
    for i in range(count):
        value = int(input(" Число " + str(i + 1) + ": "))
        result.append(value)
    return result
