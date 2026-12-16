class Employee:
    companyName = 'Python Developers'

    def __init__(self, *args):
        if len(args) < 4:
            self.id = 1000
            self.firstName = 'Unknown'
            self.lastName = 'Unknown'
            self.salary = 0
        else:
            self.id = args[0]
            self.firstName = args[1]
            self.lastName = args[2]
            self.salary = args[3]

    def print(self):
        print(f'Employee ID: {self.id}')
        print(f'First Name: {self.firstName}')
        print(f'Last Name: {self.lastName}')
        print(f'Salary: {self.salary}')

    emp1 = Employee(1213)
    emp2 = Employee(2345, 'Bob', 'Smith', 36000)