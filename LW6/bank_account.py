# bank_account.py
from datetime import datetime
from typing import List, Optional
from enum import Enum


class TransactionType(Enum):
    DEPOSIT = "deposit"
    WITHDRAWAL = "withdrawal"
    TRANSFER = "transfer"


class Transaction:
    def __init__(self, amount: float, transaction_type: TransactionType, description: str = ""):
        self.amount = amount
        self.type = transaction_type
        self.description = description
        self.timestamp = datetime.now()
        self.commission = 0.0


class InsufficientFundsError(Exception):
    pass


class InvalidAmountError(Exception):
    pass


class BankAccount:
    def __init__(self, account_number: str, owner_name: str, initial_balance: float = 0.0):
        if initial_balance < 0:
            raise InvalidAmountError("Initial balance cannot be negative")
        
        self._account_number = account_number
        self._owner_name = owner_name
        self._balance = initial_balance
        self._is_active = True
        self._transaction_history: List[Transaction] = []
        self._overdraft_limit = 0.0
        self._interest_rate = 0.02  # 2% годовых
        
        # Добавляем начальную транзакцию если есть начальный баланс
        if initial_balance > 0:
            self._transaction_history.append(
                Transaction(initial_balance, TransactionType.DEPOSIT, "Initial deposit")
            )

    @property
    def account_number(self) -> str:
        return self._account_number

    @property
    def owner_name(self) -> str:
        return self._owner_name

    @property
    def balance(self) -> float:
        return self._balance

    @property
    def is_active(self) -> bool:
        return self._is_active

    @property
    def transaction_history(self) -> List[Transaction]:
        return self._transaction_history.copy()

    @property
    def overdraft_limit(self) -> float:
        return self._overdraft_limit

    @overdraft_limit.setter
    def overdraft_limit(self, limit: float):
        if limit < 0:
            raise InvalidAmountError("Overdraft limit cannot be negative")
        self._overdraft_limit = limit

    def deposit(self, amount: float, description: str = "") -> bool:
        if not self._is_active:
            return False
        
        if amount <= 0:
            raise InvalidAmountError("Deposit amount must be positive")
        
        self._balance += amount
        transaction = Transaction(amount, TransactionType.DEPOSIT, description)
        self._transaction_history.append(transaction)
        return True

    def withdraw(self, amount: float, description: str = "") -> bool:
        if not self._is_active:
            return False
        
        if amount <= 0:
            raise InvalidAmountError("Withdrawal amount must be positive")
        
        available_balance = self._balance + self._overdraft_limit
        if amount > available_balance:
            raise InsufficientFundsError(
                f"Insufficient funds. Available: {available_balance}, requested: {amount}"
            )
        
        # Применяем комиссию за снятие если сумма больше 1000
        commission = amount * 0.01 if amount > 1000 else 0.0
        
        self._balance -= (amount + commission)
        
        transaction = Transaction(amount, TransactionType.WITHDRAWAL, description)
        transaction.commission = commission
        self._transaction_history.append(transaction)
        return True

    def transfer(self, amount: float, target_account: 'BankAccount', description: str = "") -> bool:
        if not self._is_active or not target_account._is_active:
            return False
        
        if amount <= 0:
            raise InvalidAmountError("Transfer amount must be positive")
        
        # Комиссия за перевод между разными счетами
        commission = amount * 0.005  # 0.5%
        total_amount = amount + commission
        
        available_balance = self._balance + self._overdraft_limit
        if total_amount > available_balance:
            raise InsufficientFundsError(
                f"Insufficient funds for transfer. Available: {available_balance}, required: {total_amount}"
            )
        
        # Снимаем с текущего счета
        self._balance -= total_amount
        withdrawal_transaction = Transaction(amount, TransactionType.TRANSFER, f"Transfer to {target_account.account_number}: {description}")
        withdrawal_transaction.commission = commission
        self._transaction_history.append(withdrawal_transaction)
        
        # Зачисляем на целевой счет
        target_account._balance += amount
        deposit_transaction = Transaction(amount, TransactionType.TRANSFER, f"Transfer from {self.account_number}: {description}")
        target_account._transaction_history.append(deposit_transaction)
        
        return True

    def calculate_interest(self, days: int) -> float:
        """Рассчитать проценты за указанное количество дней"""
        if not self._is_active or self._balance <= 0:
            return 0.0
        
        daily_rate = self._interest_rate / 365
        interest = self._balance * daily_rate * days
        return round(interest, 2)

    def apply_interest(self, days: int) -> bool:
        """Применить проценты за указанное количество дней"""
        if not self._is_active:
            return False
        
        interest = self.calculate_interest(days)
        if interest > 0:
            self._balance += interest
            transaction = Transaction(interest, TransactionType.DEPOSIT, f"Interest for {days} days")
            self._transaction_history.append(transaction)
            return True
        return False

    def deactivate_account(self) -> bool:
        """Деактивировать счет (нельзя если есть положительный баланс)"""
        if self._balance > 0:
            return False
        
        self._is_active = False
        return True

    def activate_account(self) -> bool:
        """Активировать счет"""
        self._is_active = True
        return True

    def get_transactions_by_type(self, transaction_type: TransactionType) -> List[Transaction]:
        """Получить транзакции по типу"""
        return [t for t in self._transaction_history if t.type == transaction_type]

    def get_total_commission_paid(self) -> float:
        """Получить общую сумму уплаченных комиссий"""
        return sum(t.commission for t in self._transaction_history)