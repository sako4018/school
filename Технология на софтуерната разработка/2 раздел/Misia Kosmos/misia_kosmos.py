
required = ["Кислородна бутилка", "Космическа храна", "Комуникационна антена"]

def show_menu():
    print()
    print("=== МИСИЯ КОСМОС ===")
    print("1. Разгледай магазина")
    print("2. Купи оборудване")
    print("3. Върни оборудване")
    print("4. Покажи инвентара")
    print("5. Провери бюджета")
    print("0. Стартирай мисията")

def show_shop(shop):
    print()
    print("--- Магазин ---")
    number = 1
    for item in shop:
        print(str(number) + ". " + item[0] + " - " + str(item[1]) + " кредита")
        number += 1

def ask_number(text):
    answer = input(text)
    if answer.isdigit():
        return int(answer)
    return -1


def buy_item(shop, inventory, budget):
    show_shop(shop)
    choice = ask_number("Номер на продукт: ")
    if choice < 1 or choice > len(shop):
        print("Невалиден избор!")
        return budget
    item = shop[choice - 1]
    if item[1] > budget:
        print("Недостатъчно средства!")
        return budget
    inventory.append(item)
    budget = budget - item[1]
    print("Закупено: " + item[0] + ". Оставащ бюджет: " + str(budget))
    return budget


def return_item(inventory, budget):
    if len(inventory) == 0:
        print("Инвентарът е празен!")
        return budget
    show_inventory(inventory)
    choice = ask_number("Номер на продукт за връщане: ")
    if choice < 1 or choice > len(inventory):
        print("Невалиден избор!")
        return budget
    item = inventory.pop(choice - 1)
    budget = budget + item[1]
    print("Върнато: " + item[0] + ". Оставащ бюджет: " + str(budget))
    return budget


def show_inventory(inventory):
    print()
    print("--- Инвентар ---")
    if len(inventory) == 0:
        print("Инвентарът е празен.")
        return
    number = 1
    total = 0
    for item in inventory:
        print(str(number) + ". " + item[0] + " - " + str(item[1]) + " кредита")
        total += item[1]
        number += 1
    print("Обща стойност: " + str(total) + " кредита")


def check_mission(inventory):
    for name in required:
        found = False
        for item in inventory:
            if item[0] == name:
                found = True
        if not found:
            return False
    return True


shop = [
    ("Кислородна бутилка", 150),
    ("Соларен панел", 250),
    ("Робот асистент", 400),
    ("Космическа храна", 80),
    ("Аптечка", 120),
    ("Комуникационна антена", 200)
]
inventory = []
budget = 1000

started = False
while not started:
    show_menu()
    choice = input("Твоят избор: ")
    if choice == "1":
        show_shop(shop)
    elif choice == "2":
        budget = buy_item(shop, inventory, budget)
    elif choice == "3":
        budget = return_item(inventory, budget)
    elif choice == "4":
        show_inventory(inventory)
    elif choice == "5":
        print("Бюджет: " + str(budget) + " кредита")
    elif choice == "0":
        if check_mission(inventory):
            print()
            for name in required:
                print("[OK] " + name)
            print("Оставащ бюджет: " + str(budget) + " кредита")
            print("Мисията е готова за старт!")
            print("3... 2... 1... Излитане към Марс!")
            started = True
        else:
            print("Липсва задължително оборудване! Нужни са: " + ", ".join(required))
    else:
        print("Невалиден избор!")
