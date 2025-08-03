using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp32
{
    public class BankAccount
    {
        public const string Bankcode = "BNK001";
        public readonly DateTime CratedDate;
        private int _accountNumber;
        private string _fullname;
        private string _nationalId;
        private string _phonenumber;
        private string _address;
        private decimal _balance;
        public string FullName
        {
            get { return _fullname; }
            set { if (string.IsNullOrEmpty(_fullname)) Console.WriteLine("no"); }


        }
        public string NationalID
        {
            get { return _nationalId;} set { if (_nationalId.Length > 14) Console.WriteLine("no"); }
        }
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }
        public string PhoneNumber 
        {
            get { return _phonenumber; }
            set {if(_phonenumber.Length!=11&& _phonenumber.StartsWith("01")) Console.WriteLine("no"); }
        }
        public decimal Balance
        {

            get { return _balance; }
            set { if (_balance < 0) Console.WriteLine("no"); }
        }
        public BankAccount()
        {
            CratedDate = DateTime.Now;
            _accountNumber = 0;
            _fullname="mohhamed";
              _nationalId="111";
            _phonenumber = "01121582652";
            _address = "banha";
            _balance = 0;
        }
        public BankAccount(string fullname,string nationalId,string phonenumber,string address,decimal balance)
        {
            _fullname = fullname;
            _nationalId = nationalId;
            _phonenumber = phonenumber;
            _address = address;
            _balance = balance;
        }
        public BankAccount(string fullname, string nationalId, string phonenumber, string address) : this(fullname, nationalId,phonenumber,address,0 )
        {
         
           
        }
        public void ShowAccountDetails()
        {
            Console.WriteLine($"bankcode {Bankcode}");
            Console.WriteLine($"accountnumber {_accountNumber}");
            Console.WriteLine($"fullname {FullName}");
            Console.WriteLine($"nationalid {NationalID}");
            Console.WriteLine($"address {Address}");
            Console.WriteLine($"balance {Balance}");
        }
        public bool IsValidNationalID(string id)
        {
            if (_nationalId.Length == 14)
                return true;
               
            
            return true;
        }
        public bool IsValidPhonenumber(string phone)
        {
            if (_phonenumber.Length == 11&&_phonenumber.StartsWith("01"))
                return true;


            return true;
        }
    }
}
