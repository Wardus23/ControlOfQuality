# test_bank_account.py
import pytest
from bank_account import BankAccount, TransactionType, InsufficientFundsError, InvalidAmountError


class TestBankAccount:
    """Тесты для класса BankAccount с использованием классической школы тестирования"""
    
    def test_initialization_with_positive_balance(self):
        account = BankAccount("12345", "John Doe", 1000.0)
        assert account.account_number == "12345"
        assert account.owner_name == "John Doe"
        assert account.balance == 1000.0
        assert account.is_active == True
        assert len(account.transaction_history) == 1
        assert account.transaction_history[0].amount == 1000.0
        assert account.transaction_history[0].type == TransactionType.DEPOSIT

    def test_initialization_with_zero_balance(self):
        account = BankAccount("12345", "John Doe", 0.0)
        assert account.balance == 0.0
        assert len(account.transaction_history) == 0

    def test_initialization_with_negative_balance_raises_error(self):
        with pytest.raises(InvalidAmountError):
            BankAccount("12345", "John Doe", -100.0)

    def test_deposit_positive_amount(self):
        account = BankAccount("12345", "John Doe", 500.0)
        initial_balance = account.balance
        initial_transaction_count = len(account.transaction_history)
        result = account.deposit(200.0, "Salary")
        assert result == True
        assert account.balance == initial_balance + 200.0
        assert len(account.transaction_history) == initial_transaction_count + 1
        assert account.transaction_history[-1].amount == 200.0
        assert account.transaction_history[-1].type == TransactionType.DEPOSIT
        assert account.transaction_history[-1].description == "Salary"

    def test_deposit_negative_amount_raises_error(self):
        account = BankAccount("12345", "John Doe", 500.0)
        with pytest.raises(InvalidAmountError):
            account.deposit(-100.0)

    def test_deposit_zero_amount_raises_error(self):
        account = BankAccount("12345", "John Doe", 500.0)
        with pytest.raises(InvalidAmountError):
            account.deposit(0.0)

    def test_deposit_to_inactive_account_fails(self):
        account = BankAccount("12345", "John Doe", 0.0)
        account.deactivate_account()
        result = account.deposit(100.0)
        assert result == False
        assert account.balance == 0.0
        assert len(account.transaction_history) == 0

    def test_withdraw_successful(self):
        account = BankAccount("12345", "John Doe", 1000.0)
        initial_balance = account.balance
        initial_transaction_count = len(account.transaction_history)
        result = account.withdraw(300.0, "Shopping")
        assert result == True
        assert account.balance == initial_balance - 300.0
        assert len(account.transaction_history) == initial_transaction_count + 1
        assert account.transaction_history[-1].amount == 300.0
        assert account.transaction_history[-1].type == TransactionType.WITHDRAWAL
        assert account.transaction_history[-1].description == "Shopping"

    def test_withdraw_with_commission(self):
        account = BankAccount("12345", "John Doe", 2000.0)
        result = account.withdraw(1500.0)
        assert result == True
        expected_commission = 1500.0 * 0.01  # 1% комиссия
        assert account.balance == 2000.0 - 1500.0 - expected_commission
        assert account.transaction_history[-1].commission == expected_commission

    def test_withdraw_with_overdraft(self):
        account = BankAccount("12345", "John Doe", 500.0)
        account.overdraft_limit = 200.0
        result = account.withdraw(600.0)
        assert result == True
        assert account.balance == 500.0 - 600.0  # Используется овердрафт

    def test_withdraw_insufficient_funds(self):
        account = BankAccount("12345", "John Doe", 500.0)
        with pytest.raises(InsufficientFundsError):
            account.withdraw(600.0)

    def test_withdraw_insufficient_funds_with_overdraft(self):
        account = BankAccount("12345", "John Doe", 500.0)
        account.overdraft_limit = 50.0
        with pytest.raises(InsufficientFundsError):
            account.withdraw(560.0)

    def test_withdraw_from_inactive_account_fails(self):
        account = BankAccount("12345", "John Doe", 1000.0)
        account.deactivate_account()
        result = account.withdraw(100.0)
        assert result == False
        assert account.balance == 1000.0

    def test_transfer_successful(self):
        account1 = BankAccount("12345", "John Doe", 1000.0)
        account2 = BankAccount("67890", "Jane Smith", 500.0)
        initial_balance1 = account1.balance
        initial_balance2 = account2.balance
        result = account1.transfer(200.0, account2, "Loan payment")
        assert result == True
        expected_commission = 200.0 * 0.005  # 0.5% комиссия
        assert account1.balance == initial_balance1 - 200.0 - expected_commission
        assert account2.balance == initial_balance2 + 200.0
        assert len(account1.transaction_history) == 2  # initial + transfer
        assert len(account2.transaction_history) == 2  # initial + transfer

    def test_transfer_insufficient_funds(self):
        account1 = BankAccount("12345", "John Doe", 100.0)
        account2 = BankAccount("67890", "Jane Smith", 500.0)
        with pytest.raises(InsufficientFundsError):
            account1.transfer(150.0, account2)

    def test_transfer_to_inactive_account_fails(self):
        account1 = BankAccount("12345", "John Doe", 1000.0)
        account2 = BankAccount("67890", "Jane Smith", 500.0)
        account2.deactivate_account()
        result = account1.transfer(200.0, account2)
        assert result == False
        assert account1.balance == 1000.0
        assert account2.balance == 500.0

    def test_transfer_from_inactive_account_fails(self):
        account1 = BankAccount("12345", "John Doe", 1000.0)
        account2 = BankAccount("67890", "Jane Smith", 500.0)
        account1.deactivate_account()
        result = account1.transfer(200.0, account2)
        assert result == False
        assert account1.balance == 1000.0
        assert account2.balance == 500.0

    def test_calculate_interest_positive_balance(self):
        account = BankAccount("12345", "John Doe", 10000.0)
        interest = account.calculate_interest(30)  # 30 дней
        expected_interest = 10000.0 * (0.02 / 365) * 30
        assert interest == round(expected_interest, 2)

    def test_calculate_interest_zero_balance(self):
        account = BankAccount("12345", "John Doe", 0.0)
        interest = account.calculate_interest(30)
        assert interest == 0.0

    def test_calculate_interest_inactive_account(self):
        account = BankAccount("12345", "John Doe", 5000.0)
        account.deactivate_account()
        interest = account.calculate_interest(30)
        assert interest == 0.0

    def test_apply_interest_successful(self):
        account = BankAccount("12345", "John Doe", 10000.0)
        initial_balance = account.balance
        initial_transaction_count = len(account.transaction_history)
        result = account.apply_interest(30)
        assert result == True
        expected_interest = 10000.0 * (0.02 / 365) * 30
        assert account.balance == initial_balance + round(expected_interest, 2)
        assert len(account.transaction_history) == initial_transaction_count + 1
        assert account.transaction_history[-1].type == TransactionType.DEPOSIT

    def test_apply_interest_no_interest_applied(self):
        account = BankAccount("12345", "John Doe", 0.0)
        result = account.apply_interest(30)
        assert result == False
        assert account.balance == 0.0

    def test_deactivate_account_successful(self):
        account = BankAccount("12345", "John Doe", 0.0)
        result = account.deactivate_account()
        assert result == True
        assert account.is_active == False

    def test_deactivate_account_with_positive_balance_fails(self):
        account = BankAccount("12345", "John Doe", 100.0)
        result = account.deactivate_account()
        assert result == False
        assert account.is_active == True

    def test_activate_account(self):
        account = BankAccount("12345", "John Doe", 0.0)
        account.deactivate_account()
        result = account.activate_account()
        assert result == True
        assert account.is_active == True

    def test_get_transactions_by_type(self):
        account = BankAccount("12345", "John Doe", 1000.0)
        account.deposit(200.0)
        account.withdraw(100.0)
        account.deposit(300.0)
        deposit_transactions = account.get_transactions_by_type(TransactionType.DEPOSIT)
        withdrawal_transactions = account.get_transactions_by_type(TransactionType.WITHDRAWAL)
        assert len(deposit_transactions) == 3
        assert len(withdrawal_transactions) == 1

    def test_get_total_commission_paid(self):
        account = BankAccount("12345", "John Doe", 2000.0)
        account.withdraw(1500.0)
        account.withdraw(200.0)
        total_commission = account.get_total_commission_paid()
        assert total_commission == 15.0

    def test_overdraft_limit_setter(self):
        account = BankAccount("12345", "John Doe", 1000.0)
        account.overdraft_limit = 500.0
        assert account.overdraft_limit == 500.0

    def test_overdraft_limit_setter_negative_raises_error(self):
        account = BankAccount("12345", "John Doe", 1000.0)
        with pytest.raises(InvalidAmountError):
            account.overdraft_limit = -100.0