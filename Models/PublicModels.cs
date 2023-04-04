using CCLUB.API.Logic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Text.Json.Serialization;

namespace CClub.API.Models
{
    public class AuthOption
    {
        public string SecureKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int ExpiresInMinutes { get; set; }

        public int AccessTokenLife { get; set; }

        public int RefreshTokenLife { get; set; }

        public int HttpOnlyCookieLife { get; set; }
    }

    public class LoginStep1
    {

        public string Mobile { get; set; }
        public CAPTCHAResult Captcha { get; set; }
        public bool Agreement { get; set; }
    }

    public class CAPTCHAResult
    {

        public string CaptchaId { get; set; }
        public string UserEnteredCaptchaCode { get; set; }

    }

    public class AuthUsers
    {
        [Required(ErrorMessage = "Username is required")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string ConfirmCode { get; set; }

        public string Signature { get; set; }

        public string Platform { get; set; }

    }



    public class IsValidUsers
    {

        public int ISValid { get; set; }



    }


    public class ResultMessage<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ResultCode { get; set; }
        public T Data { get; set; }

    }

    public class FileRefModel
    {
        public int FileRef { get; set; }
    }
    public class IsValidPhoneResult
    {
        public bool IsMobileFormatCorrect { get; set; }
        public bool IsOurCustomer { get; set; }
        public bool IsDupplicated { get; set; }
    }
    public class ResultMessage
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ResultCode { get; set; }
        public string Data { get; set; }

    }


    public class KeyData
    {
        public int key { get; set; }
        public string keyName { get; set; }
        public string keyTitle { get; set; }
        public string keyData { get; set; }
        public int isEditable { get; set; }
        public string tooltip { get; set; }
        public int state { get; set; }
        public string stateText { get; set; }
        public int isVisible { get; set; }
        public int isRequired { get; set; }
        public int maxLength { get; set; }
        public string operatorComment { get; set; }
    }

    public class KeyDataV2
    {
        public int key { get; set; }
        public string keyName { get; set; }
        public string keyTitle { get; set; }
        public string keyData { get; set; }
        public int isEditable { get; set; }
        public string tooltip { get; set; }
        public int state { get; set; }
        public string stateText { get; set; }
        public int isVisible { get; set; }
        public int isRequired { get; set; }
        public int maxLength { get; set; }
        public string operatorComment { get; set; }
        public int step { get; set; }
        public int isEdited { get; set; }

        public string type { get; set; }

        public string memo { get; set; }
    }


    public class PreviewKeyData
    {
        public string KeyName { get; set; }
        public string keyTitle { get; set; }
        public string keyData { get; set; }
    }

    public class SetKeyData
    {

        public string keyName { get; set; }
        public string keyData { get; set; }
        public int keyID { get; set; }
    }

    [Table("tblFiles")]
    public class DBFile
    {
        public string Owner { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(100)]
        public string FileType { get; set; }
        [MaxLength]
        public byte[] DataFile { get; set; }

        public long Length { get; set; }
        public DateTime? CreatedOn { get; set; }
    }

    //  "Data": {
    //    "CustCode": "1152624",
    //    "Name": "مجتمع رفاهی تفریحی روناک",
    //    "Family": "روناک",
    //    "RealName": "مجتمع رویال روناک",
    //    "NationalCode": "14005849046",
    //    "DaysFromRegister": 393,
    //    "Score": 18281298,
    //    "SaleAmount": "4,060,373,545",
    //    "SaleCount": "62",
    //    "ProfileCompletionPercent": 94
    //}

    public class ActiveAccountParam
    {
        private string _birthDay;


        public string IdNumber { get; set; }
        public string Birthday
        {
            get
            {
                return _birthDay;
            }
            set
            {
                //if (!PersianDate.ValidateParsianDate(value))
                //{
                //  throw new ArgumentException("تاریخ تولد معتبر نیست!");

                //}
                //else
                //{
                _birthDay = value;
                //}

            }
        }
        public int? Agent { get; set; }

    }
    public class OtpModel
    {
        public int Timer { get; set; }
        public int Period { get; set; }

    }

    public class OtpRequest
    {
        public string Mobile { get; set; }
        public bool AndroidFormat { get; set; }
    }

    public class OtpFirewall
    {
        public bool Overflowed { get; set; }
        public int YouNeedWait { get; set; }

        public int Period { get; set; }
    }
    public class PanelInfo
    {
        private string _saleAmount;
        private string _saleToman;
        private string _saleCount;
        private string _transaction;
        private byte[] _avatarByte;
        private int _avatar;
        public string CustCode { get; set; }
        public string Name { get; set; }
        public string Family { get; set; }
        public string RealName { get; set; }
        public string NationalCode { get; set; }
        public int DaysFromRegister { get; set; }
        public int Score { get; set; }
        public string SaleAmount
        {
            get
            {
                return this._saleAmount;
            }
            set
            {
                this._saleAmount = Utilities.CommaSeperator(Int64.Parse(value));
                this._saleToman = Utilities.CommaSeperator(Int64.Parse(value) / 10);
                this._transaction = Utilities.KiloFormat(Int64.Parse(value) / 10);
            }
        }




        public string SaleCount
        {
            get
            {
                return this._saleCount;
            }
            set
            {
                this._saleCount = Utilities.CommaSeperator(Int64.Parse(value));
            }
        }

        public int ProfileCompletionPercent { get; set; }

        public int Avatar
        {
            set
            {

                this._avatar = value;
                //if (this._avatar > 0)
                // this._avatarFile =DataIntract.GetFileFromDB(this._avatar);
            }
            get
            {
                return this._avatar;
            }


        }


        public byte[] AvatarFile
        {
            get
            {
                return _avatarByte;


            }
            set
            {
                _avatarByte = value;
            }

        }


        public string AvatarBase64
        {
            get
            {
                return DataIntract.ToBase64ImageString(_avatarByte);
            }

            set
            {

            }


        }





        //public DBFile AvatarFile
        //{
        //    get;set;

        //}

        public string SaleToman
        {

            get
            {
                return this._saleToman;
            }
            set { }
        }

        public string Transaction
        {
            get
            {
                return this._transaction;
            }
            set
            {

            }
        }

        public List<AuditState> AuditState { get; set; }

    }



    public class Announcement
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string NoteType { get; set; }
        public string InsDate { get; set; }

    }

    public class AnnouncementItem
    {

        public string Title { get; set; }
        public string Comment { get; set; }


    }


    public class AddressModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string CustCode { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public string Region { get; set; }

        public string Address { get; set; }

        public string PostCode { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }


        public int Active { get; set; }

        public int IsDefault { get; set; }


        public int ForEdit { get; set; }

    }

    public class InsertOrderSurveyResult
    {

    }
    public class CityItem
    {
        public string State { get; set; }
        public string City { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }
    }
    public class MonthItem
    {
        public int ID { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public bool IsCurrent { get; set; }

        public string Title { get; set; }
    }

    public class ContentItem
    {

        public string KeyName { get; set; }
        public string Content { get; set; }
        public string Title { get; set; }

        public string ImageURL { get; set; }
        public int Type { get; set; }
        public string Style { get; set; }
        //public int CustCode { get; set; }


    }


    public class SearchResult
    {
        public string TypeID { get; set; }
        public string SearchType { get; set; }
        public string Result { get; set; }
        public string LinkParam { get; set; }
        public string AdditionalInfo { get; set; }
    }


    public class SearchType1Result
    {
        public string Material { get; set; }
        public string MaterialDescription { get; set; }
        public string QTY { get; set; }

        public string VendorName { get; set; }

        public string SPART_NAME { get; set; }

        public string MainGroup { get; set; }

        public string SubGroup { get; set; }

        public string Price { get; set; }
    }






    public class PurchaseRecordsOverview
    {

        public string key { get; set; }
        public string OrderNO { get; set; }
        public string OrderDate { get; set; }
        public string InvoiceNO { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceType_Text { get; set; }
        public string TotalAmount { get; set; }
        public int InvoiceTypeCode { get; set; }


    }


    //  "OrderNo": 3581468,
    //"OrderDate": "1399/07/05",
    //"PreInvoiceNo": 703803382,
    //"PreInvoiceDate": "1399/07/06",
    //"InvoiceNo": "0952923083",
    //"InvoiceDate": "1399/07/07",
    //"State": 2,
    //"Items": [
    //	{
    //		"MaterialNumber": 100000,
    //		"MaterialName": "سن ايچ کول PET انگور قرمز6*1Lit",
    //		"BatchNo": "9954056",
    //		"BatchCode": " ",
    //		"Price": "90,000",
    //		"ExpireDate": "1399/12/20",
    //		"SaleQty": "5",
    //		"SaleUnit": "PAK",
    //		"ISmallUnitSaleQty": "30",
    //		"SmallUnit": "EA",
    //		"AmountUnit": "73,755",
    //		"Amount": "2,212,650",
    //		"Discount": "0",
    //		"Tax": "199,139",
    //		"NetAmount": "2,411,789"

    //          }
    public class PurchaseRecordsOverviewV2
    {

        public string key { get; set; }
        public string OrderNo { get; set; }
        public string OrderDate { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherDate { get; set; }
        public string PreInvoiceNo { get; set; }
        public string PreInvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public int State { get; set; }
    }


    public class PurchaseItem
    {
        public string key { get; set; }
        public string MaterialNumber { get; set; }
        public string MaterialInfo { get; set; }
        public string UnitInfo { get; set; }
        public string SaleUnitInfo { get; set; }
        public string Amount { get; set; }
        public string Discount { get; set; }
        public string Tax { get; set; }
        public string NetAmount { get; set; }

        public int OrderNo { get; set; }





    }

    public class PurchaseItem_V2
    {
        public string key { get; set; }
        public string MaterialNumber { get; set; }

        public string MaterialName { get; set; }
        public string Price { get; set; }

        public string CartonQty { get; set; }


        public string SaleQty { get; set; }
        public string SaleUnit { get; set; }
        public string SmallUnitSaleQty { get; set; }
        public string SmallUnit { get; set; }
        public string AmountUnit { get; set; }
        public string Amount { get; set; }

        public int Discount { get; set; }
        public string Tax { get; set; }

        public string NetAmount { get; set; }

        public string BatchNo { get; set; }
        public string ExpireDate { get; set; }
        public int IsPrize { get; set; }

    }


    //            "MaterialNumber": 100000,
    //"MaterialName": "سن ايچ کول PET انگور قرمز6*1Lit",
    //"BatchNo": "9956517",
    //"BatchCode": " ",
    //"Price": "110,000",
    //"ExpireDate": "1400/04/16",
    //"SaleQty": "30",
    //"SaleUnit": "PAK",
    //"ISmallUnitSaleQty": "180",
    //"SmallUnit": "EA",
    //"AmountUnit": "90,145",
    //"Amount": "16,226,100",
    //"Discount": "162,261",
    //"Tax": "1,445,745",
    //"NetAmount": "17,509,584"

    public class FullPurchaseRecord
    {
        public string key { get; set; }
        public string OrderNo { get; set; }
        public string OrderDate { get; set; }
        public string OrderDateString
        {
            get
            {
                var pd = new PersianTools.Core.PersianDateTime(OrderDate);

                return pd.Day + " " + pd.MonthOfYear + " " + pd.Year;


            }
            set { }
        }
        public string VoucherNo { get; set; }
        public string VoucherDate { get; set; }
        public string PreInvoiceNo { get; set; }
        public string PreInvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public int State { get; set; }

        public int DeliveryCode { get; set; }

        public int SurveyStar { get; set; }

        public string SupervisorCode { get; set; }

        public string SupervisorName { get; set; }

        public string SupervisorPhone { get; set; }

        public string basketTXT { get; set; }

        public string VisitorCode { get; set; }
        public string VisitorName { get; set; }
        public string VisitorPhone { get; set; }

        public string DistCode { get; set; }
        public string DistName { get; set; }
        public string DistPhone { get; set; }


        public List<PurchaseItem_V2> Items { get; set; }



    }

    public class T1
    {
        public string Title { get; set; }
    }

    public class T2
    {
        public string InvoiceInfo { get; set; }
        public string VoucherInfo { get; set; }
        public string OrderInfo { get; set; }
        public string TypeText { get; set; }
        public string QrCode { get; set; }
    }

    public class T3
    {
        public string SalesInfo { get; set; }
    }

    public class T4
    {
        public string PurchaseInfo { get; set; }
    }



    public class T6
    {

        public string TotalAmount { get; set; }
        public string TotalDiscount { get; set; }
        public string TotalTax { get; set; }
        public string WordAmount { get; set; }
        public string TotalNetAmount { get; set; }

    }

    public class T7
    {
        public string Cash { get; set; }
        public string Pos { get; set; }
        public string DayCheque { get; set; }
        public string InfoText { get; set; }
        public string AccountText { get; set; }
    }

    public class PurchaseDetails
    {
        public T1 T1 { get; set; }

        public T2 T2 { get; set; }

        public T3 T3 { get; set; }

        public T4 T4 { get; set; }

        public IEnumerable<PurchaseItem> Items { get; set; }

        public T6 T6 { get; set; }

        public T7 T7 { get; set; }



    }




    public class IPG
    {
        public string TerminalID { get; set; }
        public string ResNum { get; set; }
        public string Amount { get; set; }
        public string MobileNo { get; set; }
        public string CallbackUrl { get; set; }
        public string APIKey { get; set; }

    }

    public class TokenResult
    {
        public string Token { get; set; }
    }

    public class DateRangeElement
    {

        public int year { get; set; }
        public int month { get; set; }
        public int day { get; set; }
    }
    public class RangeDate
    {
        public DateRangeElement from { get; set; }
        public DateRangeElement to { get; set; }

    }



    public class PaymentCallback
    {
        public string MID { get; set; }
        public string ResNum { get; set; }
        public string RefNum { get; set; }
        public string TraceNo { get; set; }
        public string CustomerRefNum { get; set; }
        public string redirectURL { get; set; }
        public string State { get; set; }
        public string CardHashPan { get; set; }
        public string CardMaskPan { get; set; }
        public string Token { get; set; }
        public string transactionAmount { get; set; }
        public string userId { get; set; }
        public string emailAddress { get; set; }
        public string mobileNo { get; set; }



    }

    public class PaymentVerificationResult
    {
        public string Content { get; set; }
        public string StatusDescription { get; set; }
        public HttpStatusCode StatusCode { get; set; }
    }

    public class _pvResponse
    {
        public bool Ok;
    }
    public class PaymentVerificationResultContent
    {
        public string Message;
        public _pvResponse Response;
    }


    public class StoreValueResult
    {
        public string value;
        public DateTime InsertedDateTime;
    }

    public class CreditStatus
    {
        public string PDFUrl { get; set; }
        public string Score { get; set; }
        public string ScoreDesc { get; set; }
        public string Risk { get; set; }
        public string Shamsidate { get; set; }
        public string Time { get; set; }
    }

    public class Ticket
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string LastUpdateText { get; set; }
        public int TicketStatusID { get; set; }
        public string StatusName { get; set; }
        public string Message { get; set; }
        public string DepartmentName { get; set; }
        public string PriorityText { get; set; }
        public string ShamsiDate { get; set; }
        public string Time { get; set; }
        public int DepartmentID { get; set; }
        public string PriorityID { get; set; }
        public string Issue { get; set; }
        public int FileRef { get; set; }
        public int MessageRef { get; set; }

    }

    // {"Title":"موضوع تیکت","DepartmentID":5,"PriorityID":1,"Issue":"پیام تیکت","FileRef":339}

    public class NewTicket
    {
        public string Title { get; set; }
        public int DepartmentID { get; set; }
        public int PriorityID { get; set; }
        public string Issue { get; set; }
        public int FileRef { get; set; }
    }



    public class Department
    {
        public int ID { get; set; }

        public string DepartmentName { get; set; }
    }

    public class Priority
    {
        public int ID { get; set; }
        public string PriorityText { get; set; }
    }

    public class TicketMessage
    {
        public int ID { get; set; }
        public string Message { get; set; }
        public string Sender { get; set; }
        public string ShamsiDate { get; set; }
        public string DepartmentName { get; set; }
        public string Time { get; set; }
        public int FileRef { get; set; }
        public int ReplyRef { get; set; }
        public int IsCustomer { get; set; }
    }

    public class NewTicketMessage
    {
        public int TicketID { get; set; }
        public string Message { get; set; }
        public int FileRef { get; set; }
        public string MobileNo { get; set; }
        public int ReplyRef { get; set; }
        public int IsCustomer { get; set; }
        public int AvatarRef { get; set; }
    }

    public class SurveyDto
    {
        public int questionRef { get; set; }

        public List<int> values { get; set; }

    }
    public class Survey
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string HeaderText { get; set; }
        public string SurveyText { get; set; }
        public string FooterText { get; set; }
        public int Status { get; set; }
        public string ShamsiDate { get; set; }
        public int IsAnswered { get; set; }
        public int QCount { get; set; }

    }

    public class SurveyQuestion
    {
        public int ID { get; set; }
        public int SurveyRef { get; set; }
        public int QuestionNo { get; set; }
        public string QuestionText { get; set; }
        public string QuestionTypeRef { get; set; }
        public int IsForce { get; set; }
        public string Comment { get; set; }

    }

    public class SurveyQuestionItem
    {
        public int ID { get; set; }
        public int HdrRef { get; set; }
        public string Answer { get; set; }

    }

    public class SurveyAtom
    {
        public int ID { get; set; }
        public int SurveyRef { get; set; }
        public int QuestionNo { get; set; }
        public string QuestionText { get; set; }
        public string QuestionTypeRef { get; set; }
        public int IsForce { get; set; }
        public string Comment { get; set; }

        public List<SurveyQuestionItem> Options { get; set; }


    }


    public class OrderSurvey
    {
        public int ID { get; set; }
        public string ViewPoint { get; set; }

        public int Type { get; set; }

        public string TypeTitle { get; set; }

    }
    public class MyFav
    {
        public int Material { get; set; }
        public string MaterialDescription { get; set; }


    }

    #region OrderSurvey


    public class OrderSurveyResult
    {
        public string OrderNO { get; set; }
        public int StarCount { get; set; }

        public int[] ResultId { get; set; }
    }




    #endregion


    #region FAQ

    public class FullFaqList
    {
        public int ID { get; set; }
        public string Title { get; set; }

        public List<Faq> FAQs { get; set; }
    }
    public class FaqCat
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string LastUpdate { get; set; }

    }

    public class Faq
    {
        public int ID { get; set; }
        public int OrderNo { get; set; }
        public int CatRef { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Description { get; set; }
        public int IsVisible { get; set; }
        public int Responded { get; set; }


    }




    #endregion

    #region Score

    public class ScoreRule
    {
        public int ID { get; set; }
        public int BannerRef { get; set; }

        public string Title { get; set; }

        public string Memo { get; set; }

        public int Point { get; set; }
    }
    public class Score
    {
        public int ID { get; set; }
        //public int SpentScore { get; set; }
        //public int EarnedScore { get; set; }
        //public int TotalCumulative { get; set; }
        //public string ShamsiDate { get; set; }
        //public string Memo { get; set; }

        public int Point { get; set; }
        public string Title { get; set; }
        public string ShamsiDate { get; set; }



    }

    public class GiftDetails
    {
        public string DetailAsHtml { get; set; }
    }

    public class camelCaseCoupon
    {

        public int categoryID { get; set; }

        public string categoryName { get; set; }
        public int giftID { get; set; }
        public string giftName { get; set; }
        public string giftDescription { get; set; }

        public int required_Points { get; set; }
        public string giftCode { get; set; }
        public int totalQty { get; set; }
        public int remainQty { get; set; }
        public string shamsiDate { get; set; }

        public string expireDate { get; set; }


        public int untilExpiration { get; set; }
        public string startDate { get; set; }

        public string endDate { get; set; }

        public int untilEnd { get; set; }
        public int duration { get; set; }
        public int flag { get; set; }

        public string flag_Desc { get; set; }

        public string untilExpiration_Desc { get; set; }

        public int custCurrentScore { get; set; }

        public int scoreToGift { get; set; }

    }
    public class Coupon
    {

        public int CategoryID { get; set; }

        public string CategoryName { get; set; }
        public int GiftID { get; set; }
        public string GiftName { get; set; }
        public string GiftDescription { get; set; }

        public int Required_Points { get; set; }
        public string GiftCode { get; set; }
        public int TotalQty { get; set; }
        public int RemainQty { get; set; }
        public string ShamsiDate { get; set; }

        public string ExpireDate { get; set; }


        public int UntilExpiration { get; set; }
        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public int UntilEnd { get; set; }
        public int Duration { get; set; }
        public int Flag { get; set; }

        public string Flag_Desc { get; set; }

        public string UntilExpiration_Desc { get; set; }

        public int CustCurrentScore { get; set; }

        public int ScoreToGift { get; set; }

    }

    #endregion


    #region Message

    public class AdminMessage
    {

        public string Mobile { get; set; }
        public string Token { get; set; }
        public string MessageBody { get; set; }



    }


    // UUID: uuidv4(), Body: clientMessage , IsClient:1, Time: d.getTime() , DeliveryStatus:0

    public class Message
    {

        public string UUID { get; set; }
        public string Body { get; set; }
        public int IsClient { get; set; }
        public string Time { get; set; }
        public int DeliveryStatus { get; set; }
        public string Nickname { get; set; }

    }
    #endregion

    #region Notification

    public class Notification
    {
        public string ID { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public int Type { get; set; }
        public bool Unread { get; set; }
        public string EventDateTime { get; set; }
        public string ShamsiDate { get; set; }

        public string EventDateCaption { get; set; }


    }


    public class AdminNotification
    {
        public string Token { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public int Type { get; set; }
        public string Mobile { get; set; }


    }


    public class ClientNotification
    {
        public int ID { get; set; }

        public string Title { get; set; }
        public string Message { get; set; }
        public int Type { get; set; }



    }

    #endregion


    #region Accounting

    public class MyAccounting
    {
        public List<MonthlySaleData> MonthlySaleData { get; set; }

        public List<ChequeStatus> ChequeStatusData { get; set; }
        public List<Cheque> ChequeData { get; set; }

        public List<OpenInvoice> OpenInvoiceData { get; set; }

        public Credit Credit { get; set; }

        public PurchaseProfit Profit { get; set; }

        public List<ChequeStatusType> ChequeTypeList { get; set; }
    }
    public class MonthlySaleData
    {
        private string _name;
        public string Month
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }

        //public string name
        //{
        //    get
        //    {
        //        return _name;
        //    }
        //    set
        //    {
        //        //_name = value;
        //    }
        //}
        public long SaleAmount { get; set; }
    }


    public class ChequeStatus
    {
        public string CustomerCode { get; set; }
        public string Chq_Status_Cnt { get; set; }
        public string TotalChq_Cnt { get; set; }
        public int Percentage { get; set; }
        public string Status { get; set; }
        public string ChequeStatusName { get; set; }

    }
    public class Cheque
    {
        public string CustomerCode { get; set; }
        public string ChequeNo { get; set; }
        public string Bank { get; set; }
        public string PostingDate { get; set; }
        public string DueDate { get; set; }

        public int Status { get; set; }
        public string ChequeCurrentStatus { get; set; }
        public string Amount { get; set; }


    }

    public class Credit
    {

        public int CreditAmount { get; set; }
        public int CreditRemain { get; set; }
        public string PaymentType { get; set; }
        public int PaymentTypeRef { get; set; }
        public DateTime AssignedDate { get; set; }

    }

    public class ChequeStatusType
    {
        public string Title { get; set; }
        public int TypeRef { get; set; }
    }
    public class OpenInvoice
    {
        public string _ammount;
        public string CustCode { get; set; }
        public string BillNo { get; set; }
        public string BillSaleType { get; set; }
        public string BillTyp { get; set; }
        public string Payment { get; set; }
        public string PaymentType { get; set; }
        public string Amount
        {

            get
            {
                return this._ammount;
            }
            set
            {
                this._ammount = Utilities.CommaSeperator(Int64.Parse(value));
            }
        }

        public string SaleDate { get; set; }

    }


    public class PurchaseProfit
    {
        public int QuarterlyProfit { get; set; }
        public int SixMonthsProfit { get; set; }
        public int YearlyProfit { get; set; }
    }

    #endregion

    #region Catalog

    public class Brand
    {
        public string ID { get; set; }
        public string Title { get; set; }
    }

    public class SubBrand
    {
        public int ID { get; set; }
        public string Title { get; set; }

        public string SubBrandTag { get; set; }
    }
    public class DivisionMatGroup
    {
        public string BrandID { get; set; }
        public string BrandName { get; set; }

    }

    public class SubDivision
    {
        public string DivisionID { get; set; }
        public string Division { get; set; }
        public string BrandID { get; set; }
        public string Brand { get; set; }
        public int MainGroupID { get; set; }
        public string MainGroup { get; set; }


    }
    public class BrandMatGroup
    {
        public string ID { get; set; }
        public string Title { get; set; }

        public int PH3 { get; set; }
        public string Material { get; set; }

        public string MaterialDescription { get; set; }

        public string Qty { get; set; }

        public string Price { get; set; }


        public bool IsFavourit { get; set; }

        public string Ph1Title { get; set; }

        public string Ph2Title { get; set; }


        public string Netweight { get; set; }

        public string ConsumerPrice { get; set; }


        public string Unit { get; set; }

        public string UnitQty { get; set; }


    }


    #endregion

    #region GEO
    public class Cord
    {
        public string lat { get; set; }
        public string lng { get; set; }
    }

    public class geom
    {
        public string type { get; set; }
        public List<string> coordinates { get; set; }

    }

    public class ReverseGeo
    {
        public string address { get; set; }

        public string postal_address { get; set; }

        public string address_compact { get; set; }
        public string primary { get; set; }
        public string name { get; set; }
        public string poi { get; set; }

        public string country { get; set; }
        public string province { get; set; }
        public string county { get; set; }
        public string district { get; set; }
        public string rural_district { get; set; }
        public string city { get; set; }

        public string village { get; set; }

        public string region { get; set; }

        public string neighbourhood { get; set; }

        public string last { get; set; }

        public string plaque { get; set; }

        public string postal_code { get; set; }

        public geom geom { get; set; }

    }

    #endregion

    #region Order

    public class OrderStat
    {
        public int State { get; set; }
        public int InvoiceCnt { get; set; }
    }
    #endregion

    #region Audit

    public class AuditState
    {
        public string SectionUID { get; set; }
        public string Title { get; set; }

        public int ActiveState { get; set; }

        //0 تقاضای فعال سازی نداده
        //1 در حال بررسی
        //2 فعال شده
        //3 رد شده
        //public bool IsActivated { get; set; }
    }

    #endregion

    #region Support

    public class BasketCat
    {
        public string Category { get; set; }
    }
    public class CustomerVisitorInfo
    {
        public string VisitorTitle { get; set; }
        public string VisitorName { get; set; }
        public string VisitorPhone { get; set; }

        public string SupervisorTitle { get; set; }
        public string SupervisorName { get; set; }

        public string SupervisorPhone { get; set; }

        public string BasketTxt { get; set; }

        public string BasketRef { get; set; }



    }
    public class SupportCatList
    {
        public int CatRef { get; set; }
        public string Caption { get; set; }


    }

    public class SupportTicket
    {
        public int Id { get; }
        public int CatRef { get; set; }

        public string CatCaption { get; set; }
        public string Memo { get; set; }

        public int DocRef { get; set; }

        public int State { get; set; }

        public string StateTitle { get; set; }

        public string ShamsiDate { get; set; }

        public string ResponseMemo { get; set; }


    }


    #endregion

    public class FileInfo
    {
        public string base64Data { get; set; }
        public byte[] fileData { get; set; }
        public int length { get; set; }
    }


    public class PromoCat
    {
        [JsonPropertyName("CatRef")]
        public string SPART { get; set; }

        public string SPART_Name { get; set; }
    }

    public class PromoSubCat
    {
        public string SPART { get; set; }
        public string PH2 { get; set; }


        public string PH21 { get; set; }
    }

    public class PromoRaw
    {
        public int HdrCaptionRef { get; set; }

        public string HdrCaption { get; set; }

        public string VKORG { get; set; }

        public string PRHDA { get; set; }

        public string MaterialGroup { get; set; }


        public string Dis_Condition { get; set; }

        public string Dis_Rule { get; set; }

        public string PrizeName { get; set; }

        public string R1 { get; set; }

        public string PrizeCode { get; set; }
        public int IsPrizeBOM { get; set; }
    }

    public class PromoItem
    {
        public string VKORG { get; set; }

        public string PRHDA { get; set; }

        public string MaterialGroup { get; set; }


        public string Dis_Condition { get; set; }

        public string Dis_Rule { get; set; }

        public string PrizeName { get; set; }

        public string R1 { get; set; }

        public string PrizeCode { get; set; }
        public int IsPrizeBOM { get; set; }
    }


    public class Promo
    {
        public int HdrCaptionRef { get; set; }

        public string HdrCaption { get; set; }

        public List<PromoItem> Items { get; set; }

    }


    public class PromoMatRequest
    {
        public string VKORG { get; set; }
        public string PRHDA { get; set; }
        public string MaterialGroup { get; set; }

        public string BomPrizeCode { get; set; }
    }
    public class PromoMat
    {

        public List<string> MaterialDescription { get; set; }
        public List<string> MaterialBOMDescription { get; set; }
    }


}


