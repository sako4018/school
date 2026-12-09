# Задача 2: клас BankAccount
class BankAccount:
    def __init__(self, account_number, account_holder_name, balance=0.0):
        self.account_number = account_number
        self.account_holder_name = account_holder_name
        self.balance = balance

    def deposit(self, amount):
        if amount > 0:
            self.balance = self.balance + amount
            print(f"Внесени {amount:.2f} лв. Нов баланс: {self.balance:.2f} лв.")
        else:
            print("Грешка: сумата трябва да е положителна.")

    def withdraw(self, amount):
        if amount <= 0:
            print("Грешка: сумата трябва да е положителна.")
        elif amount > self.balance:
            print(f"Грешка: недостатъчна наличност. Баланс: {self.balance:.2f} лв., искани: {amount:.2f} лв.")
        else:
            self.balance = self.balance - amount
            print(f"Изтеглени {amount:.2f} лв. Нов баланс: {self.balance:.2f} лв.")

    def get_balance(self):
        return self.balance


account = BankAccount("BG80BNBG96611020304050", "Иван Иванов")
print(f"Сметка на {account.account_holder_name} (№ {account.account_number})")

account.deposit(500)
account.withdraw(200)
account.withdraw(1000)  # няма достатъчно пари

print(f"Краен баланс: {account.get_balance():.2f} лв.")
