using System.Collections;
public class Bank
{
    private static Hashtable accounts = new Hashtable();

    private Bank()
    {

    }
    public static long CreateAccount()
    {
        BankAccount ba = new BankAccount();
        long acoountNumber = ba.Number();
        accounts[acoountNumber] = ba;
        return acoountNumber;
    }

    public static long CreateAccount(AccountType aType, decimal aBal)
    {
        BankAccount ba = new BankAccount(aType, aBal);
        long acoountNumber = ba.Number();
        accounts[acoountNumber] = ba;
        return acoountNumber;
    }
    public static long CreateAccount(AccountType aType)
    {
        BankAccount ba = new BankAccount(aType);
        long acoountNumber = ba.Number();
        accounts[acoountNumber] = ba;
        return acoountNumber;
    }

    public static long CreateAccount(decimal aBal)
    {
        BankAccount ba = new BankAccount(aBal);
        long acoountNumber = ba.Number();
        accounts[acoountNumber] = ba;
        return acoountNumber;
    }

    public static bool CloseAccount(long accountNumber)
    {
        BankAccount accToClose = (BankAccount)accounts[accountNumber];
        if (accToClose != null)
        {
            accounts.Remove(accountNumber);
            accToClose.Dispose();
            return true;
        }
        else
        {
            return false;
        }       

    }

    public static BankAccount GetAccount(long accountNumber)
    {
        return (BankAccount)accounts[accountNumber];
    }
}
