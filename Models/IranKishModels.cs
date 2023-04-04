namespace CCLUB.API.Models
{
    public class TransferModel

    {
        public string key { get; set; }
        public string nationalCode { get; set; }
        public string urlReferer { get; set; }
        public string mobile { get; set; }

    }


    public class AccountTransferModel

    {
        public string key { get; set; }

        public string urlReferer { get; set; }

        public string kind { get; set; }

        public string mobile { get; set; }

    }

    public class DesktopAuthModel
    {
        public string channel { get; set; }
        public string transferModel { get; set; }
    }


    public class TransferModelInResponse
    {
        public string key { get; set; }
        public string urlReferer { get; set; }
        public string token { get; set; }
        public string startdDatetime { get; set; }
        public string Ip { get; set; }

        public string kind { get; set; }

        public string mobile { get; set; }

        public string accountNumberG { get; set; }

    }
    public class TransferResponse
    {
        public string Name
        {
            get;
            set;
        }

        public TransferModelInResponse TransferModel
        {
            get;
            set;
        }

        public string Mobile { get; set; }
        public bool Result { get; set; }
    }
    public class CreditRequestResult
    {
        public int TriedStep { get; set; }
    }




}





//{\"NationalCodeEncEncode\":null,\"Status\":false,\"ResponseCode\":0,\"Message\":null,\"Amount\":0,\"Result\":false}
public class EhrazResponse
{
    public string NationalCodeEncEncode { get; set; }

    public bool Status { get; set; }

    public int ResponseCode { get; set; }

    public string Message { get; set; }

    public int Amount { get; set; }

    public bool Result { get; set; }
}


public class AccountStateResult
{
    public string AccountNumber { get; set; }
    public string CardNumber { get; set; }
}

public class AccountStateResponse
{

    public string NationalCodeEncEncode { get; set; }
    public bool Status { get; set; }
    public int ResponseCode { get; set; }
    public string Message { get; set; }
    public int Amount { get; set; }
    public AccountStateResult Result { get; set; }
}


public class IdentityResult
{
    public string fName { get; set; }
    public string lName { get; set; }
    public string fatherName { get; set; }
    public string firstNameLatin { get; set; }
    public string lastNameLatin { get; set; }
    public string nationalCode { get; set; }
    public string mobile { get; set; }
    public string birthDate { get; set; }
}

public class GetPersonalInfoResponse
{
    public string NationalCodeEncEncode { get; set; }

    public bool Status { get; set; }

    public int ResponseCode { get; set; }

    public string Message { get; set; }

    public int Amount { get; set; }

    public IdentityResult Result { get; set; }
}

//{\"NationalCodeEncEncode\":null,\"Status\":false,\"ResponseCode\":0,\"Message\":null,\"Amount\":0,\"Result\":null}