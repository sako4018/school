def mean(data):
    if len(data) == 0:
        return 0
    return sum(data) / len(data)


def median(data):
    if len(data) == 0:
        return 0
    sorted_data = sorted(data)
    n = len(sorted_data)
    mid = n // 2
    if n % 2 == 1:
        return sorted_data[mid]
    else:
        return (sorted_data[mid - 1] + sorted_data[mid]) / 2


def variance(data):
    if len(data) == 0:
        return 0
    m = mean(data)
    total = 0
    for x in data:
        total += (x - m) ** 2
    return total / len(data)
