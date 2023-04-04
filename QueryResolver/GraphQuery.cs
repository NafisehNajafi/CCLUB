using CClub.API.Models;
using CCLUB.API.Logic;
using fastJSON;
using HotChocolate.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CCLUB.API.QueryResolver
{

    public class GraphQuery
    {
        [Authorize]

        public async Task<PanelInfo> PanelInfo(ClaimsPrincipal claimsPrincipal)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            PanelInfo panelInfo = await DataIntract.GetPanelInfo(mobile);
            panelInfo.AuditState = await DataIntract.GetAuditState(mobile);
            return panelInfo;
        }


        public async Task<List<CityItem>> Cities(ClaimsPrincipal claimsPrincipal)
        {

            List<CityItem> cities = await DataIntract.GetCities();
            return cities;
        }

        public async Task<List<CityItem>> Provinces(ClaimsPrincipal claimsPrincipal)
        {
            List<CityItem> cities = await DataIntract.GetProvinces();

            return cities;
        }

        public async Task<List<AddressModel>> AddressList(ClaimsPrincipal claimsPrincipal)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<AddressModel> addressList = await DataIntract.GetAddressList(mobile);

            return addressList;
        }

        public async Task<List<ContentItem>> GetContent(ClaimsPrincipal claimsPrincipal)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            return await DataIntract.GetContent(mobile);
            // Carry on...
        }

        public async Task<List<OrderStat>> GetPurchaseStat(ClaimsPrincipal claimsPrincipal)
        {
            /*type: 0|1 => در حال پردازش  */
            /*type: 2 => فاکتور شده */
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<OrderStat> orderStat = await DataIntract.GetPurchaseStat(mobile);
            return orderStat;
        }


        public async Task<List<Notification>> GetNotificationList(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Notification> notificationList = await DataIntract.GetNotificationList(mobile, 1000);
            return notificationList;
        }


        public async Task<int> GetNotificationCount(ClaimsPrincipal claimsPrincipal, bool unread)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            int notificationCount = await DataIntract.GetNotificationCount(mobile, -1, unread);
            return notificationCount;
        }


        public async Task<MyAccounting> GetMyAccounting(ClaimsPrincipal claimsPrincipal)
        {


            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            MyAccounting myAccount = await DataIntract.GetMyAccountingInfo(mobile);




            return myAccount;
        }

        public async Task<List<KeyDataV2>> GetProfile(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<KeyDataV2> profileList = await DataIntract.GetProfile(mobile);
            return profileList;
        }

        public async Task<List<Survey>> GetSurveyList(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Survey> surveytList = await DataIntract.GetSurveyList(mobile);
            return surveytList;
        }

        public async Task<List<SurveyQuestion>> GetSurveyQuestionList(ClaimsPrincipal claimsPrincipal, int SurveyRef)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<SurveyQuestion> surveytList = await DataIntract.GetSurveyQuestionList(SurveyRef);
            return surveytList;
        }

        public async Task<List<SurveyAtom>> GetSurveyQuestionAnswerList(ClaimsPrincipal claimsPrincipal, int SurveyRef)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<SurveyQuestion> surveytList = await DataIntract.GetSurveyQuestionList(SurveyRef);
            List<SurveyQuestionItem> surveyOptionList = await DataIntract.GetAllSurveyQuestionItemList(SurveyRef);
            List<SurveyAtom> surveyAtom = new List<SurveyAtom>();

            foreach (SurveyQuestion q in surveytList)
            {

                List<SurveyQuestionItem> optionList = surveyOptionList.Where(i => i.HdrRef == q.ID).ToList();

                surveyAtom.Add(new SurveyAtom()
                {
                    ID = q.ID,
                    SurveyRef = q.SurveyRef,
                    QuestionNo = q.QuestionNo,
                    QuestionText = q.QuestionText,
                    QuestionTypeRef = q.QuestionTypeRef,
                    IsForce = q.IsForce,
                    Comment = q.Comment,
                    Options = optionList
                });

            }

            return surveyAtom;
        }


        public async Task<List<SurveyQuestionItem>> GetSurveyAllQuestionItemList(ClaimsPrincipal claimsPrincipal, int SurveyRef)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<SurveyQuestionItem> surveytList = await DataIntract.GetAllSurveyQuestionItemList(SurveyRef);
            return surveytList;
        }

        public async Task<List<FaqCat>> GetFAQCatList(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<FaqCat> FAQCatList = await DataIntract.GetFAQCat(mobile);
            return FAQCatList;
        }


        //public async Task<List<FullFaqList>> GetFAQList(ClaimsPrincipal claimsPrincipal)
        //{
        //    var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        //    List<FaqCat> FAQCatList = await DataIntract.GetFAQCat(mobile);


        //    List<FullFaqList> FullFaqList = new List<FullFaqList>();

        //    foreach (FaqCat cat in FAQCatList)
        //    {
        //        FullFaqList FullFAQ = new FullFaqList();
        //        FullFAQ.ID = cat.ID;
        //        FullFAQ.Title = cat.Title;

        //        List<Faq> FAQList = await DataIntract.GetFAQ(mobile, cat.ID);
        //        FullFAQ.FAQs = FAQList;

        //        FullFaqList.Add(FullFAQ);

        //    }
        //    return FullFaqList;
        //}

        public async Task<List<FullFaqList>> GetFAQList(ClaimsPrincipal claimsPrincipal, int CatRef = -1)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<FaqCat> FAQCatList = await DataIntract.GetFAQCat(mobile);

            if (CatRef > 0) FAQCatList = FAQCatList.Where(x => x.ID == CatRef).ToList();

            List<FullFaqList> FullFaqList = new List<FullFaqList>();

            foreach (FaqCat cat in FAQCatList)
            {
                FullFaqList FullFAQ = new FullFaqList();
                FullFAQ.ID = cat.ID;
                FullFAQ.Title = cat.Title;

                List<Faq> FAQList = await DataIntract.GetFAQ(mobile, cat.ID);
                FullFAQ.FAQs = FAQList;

                FullFaqList.Add(FullFAQ);

            }
            return FullFaqList;

        }

        public async Task<List<MyFav>> GetMyFavList(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<MyFav> favList = await DataIntract.GetMyFavList(mobile);
            return favList;
        }

        public async Task<List<Coupon>> GetCouponList(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Coupon> CouponList = await DataIntract.GetCouponList(mobile);
            return CouponList;
        }
        public async Task<Coupon> GetCoupon(ClaimsPrincipal claimsPrincipal, int giftRef)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            Coupon coupon = await DataIntract.GetCoupon(mobile, giftRef);
            return coupon;
        }




        public async Task<GiftDetails> GetCouponDetails(ClaimsPrincipal claimsPrincipal, int giftRef)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            return await DataIntract.GetGiftDetails(mobile, giftRef);

        }
        public async Task<List<Brand>> GetDivisionList(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Brand> diviList = await DataIntract.GetDivisionList(mobile);
            return diviList;
        }


        //public async Task<List<SubDivision>> GetAllDivisionList(ClaimsPrincipal claimsPrincipal)
        //{

        //    var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        //    List<SubDivision> diviList = await DataIntract.GetAllDivision(mobile);
        //    return diviList;
        //}


        //public async Task<List<BrandMatGroup>> GetDivisionMat(ClaimsPrincipal claimsPrincipal,int DivisionRef )
        //{

        //    var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        //    List<BrandMatGroup> brandMat = await DataIntract.GetSubDivision(mobile, DivisionRef, 0, 9999);
        //    return brandMat;
        //}



        //public async Task<List<Brand>> GetDivisionList(ClaimsPrincipal claimsPrincipal)
        //{

        //    var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        //    List<Brand> diviList = await DataIntract.GetBrandList(mobile, 1);
        //    return diviList;
        //}

        public async Task<List<Brand>> GetBrandList(ClaimsPrincipal claimsPrincipal, string division)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Brand> brandList = await DataIntract.GetBrandList(mobile, division);
            return brandList;
        }

        public async Task<List<SubBrand>> GetSubBrandList(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<SubBrand> brandMat = await DataIntract.GetSubBrandList(mobile);
            return brandMat;
        }


        public async Task<string> GetCoreVersion(ClaimsPrincipal claimsPrincipal)
        {

            return await DataIntract.GetConfigAsync("CoreVersion");

        }

        public async Task<List<SupportCatList>> GetSupportCatList(ClaimsPrincipal claimsPrincipal)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            return await DataIntract.GetSupportCatList(mobile);

        }

        public async Task<List<SupportTicket>> GetSupportTicketList(ClaimsPrincipal claimsPrincipal)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            return await DataIntract.GetSupportTicketList(mobile);

        }


        public async Task<List<Score>> GetScoreList(ClaimsPrincipal claimsPrincipal)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            return await DataIntract.GetScoreList(mobile);

        }

        public async Task<List<ScoreRule>> GetScoreRules(ClaimsPrincipal claimsPrincipal)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            return await DataIntract.GetScoreRules(mobile);

        }


        public async Task<List<SearchResult>> SearchOn(ClaimsPrincipal claimsPrincipal, string term)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            return await DataIntract.DoSearch(mobile, term);

        }

        public FileInfo GetFile(ClaimsPrincipal claimsPrincipal, int fileRef)
        {



            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            Byte[] dbfile = DataIntract.GetFileFromDB(fileRef, mobile).DataFile;

            return new FileInfo { fileData = dbfile, length = dbfile.Length };



        }

        public async Task<FileInfo> GetNationalCardImage(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            int fileRef;

            List<KeyDataV2> profileList = await DataIntract.GetProfile(mobile);



            string keyData = profileList.Where(r => r.key == 22).FirstOrDefault().keyData;

            if (int.TryParse(keyData, out fileRef))
            {
                //Byte[] dbfile = DataIntract.GetFileFromDB(fileRef, mobile).DataFile;
                //return new FileInfo { fileData = dbfile, length = dbfile.Length };

                string base64img = DataIntract.ToBase64ImageString(DataIntract.GetFileFromDB(fileRef, mobile).DataFile);

                return new FileInfo { base64Data = base64img, fileData = null, length = 0 };
            }
            return new FileInfo { fileData = null, length = 0, base64Data = null };

        }

        #region purchase_records
        public async Task<List<FullPurchaseRecord>> GetPurchaseRecordsByRange(ClaimsPrincipal claimsPrincipal, int state, int from, int fetchCount)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            string json_string = await DataIntract.GetPurchaseByRange(mobile, state, from, fetchCount, false);

            List<FullPurchaseRecord> obj = json_string.Length > 0 ? JSON.ToObject<List<FullPurchaseRecord>>(json_string) : new List<FullPurchaseRecord>();

            return obj;

        }


        public async Task<List<FullPurchaseRecord>> GetPurchaseRecordsByID(ClaimsPrincipal claimsPrincipal, int orderNo, int state)
        {
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            string json_string = await DataIntract.GetPurchaseByID(mobile, orderNo, state);

            List<FullPurchaseRecord> obj = json_string.Length > 0 ? JSON.ToObject<List<FullPurchaseRecord>>(json_string) : new List<FullPurchaseRecord>();

            return obj;

        }

        #endregion


        public async Task<List<OrderSurvey>> GetOrderSurvey(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<OrderSurvey> orderSurveyList = await DataIntract.GetOrderSurvey(mobile);
            return orderSurveyList;
        }


        public async Task<List<CustomerVisitorInfo>> GetRelatedVisitor(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<CustomerVisitorInfo> vistiorList = await DataIntract.GetRelatedVisitor(mobile);

            return vistiorList;
        }

        public async Task<List<BasketCat>> GetBasketList(ClaimsPrincipal claimsPrincipal, string BasketRef)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            List<BasketCat> basketList = await DataIntract.GetBasketMaterial(mobile, BasketRef);

            return basketList;
        }


        public async Task<List<BrandMatGroup>> GetBrandMat(ClaimsPrincipal claimsPrincipal, string brandTag, int subBrandRef, int from, int to)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            List<BrandMatGroup> brandMat = await DataIntract.GetSubBrand(mobile, brandTag, subBrandRef, from, to);



            return brandMat;
        }

        public async Task<List<PromoCat>> GetPromoCat(ClaimsPrincipal claimsPrincipal)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            List<PromoCat> promoCat = await DataIntract.GetPromoCatList(mobile);



            return promoCat;
        }


        public async Task<List<PromoSubCat>> GetPromoSubCatList(ClaimsPrincipal claimsPrincipal, string spart)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            List<PromoSubCat> promoSubCat = await DataIntract.GetPromoSubCatList(mobile, spart);



            return promoSubCat;
        }


        public async Task<List<Promo>> GetPromo(ClaimsPrincipal claimsPrincipal, string spart, string ph2)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            List<Promo> promo = await DataIntract.GetPromo(mobile, spart, ph2);


            return promo;
        }


        public async Task<PromoMat> GetPromoMat(ClaimsPrincipal claimsPrincipal, string vkorg, string prhda, string materialGroup, string bomPrizeCode)
        {

            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            PromoMatRequest promoMatRequest = new PromoMatRequest();

            promoMatRequest.VKORG = vkorg;
            promoMatRequest.PRHDA = prhda;

            promoMatRequest.MaterialGroup = materialGroup;

            promoMatRequest.BomPrizeCode = bomPrizeCode;


            PromoMat promoMats = await DataIntract.getCombinedPromoMat(mobile, promoMatRequest);


            return promoMats;
        }

        public async Task<PromoMat> HdrCaptionRef(ClaimsPrincipal claimsPrincipal, string VKORG, string PRHDA, string MAT, string BOM)
        {
            PromoMatRequest pr = new PromoMatRequest();
            var mobile = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            pr.VKORG = VKORG;
            pr.PRHDA = PRHDA;
            pr.MaterialGroup = MAT;
            pr.BomPrizeCode = BOM;
            PromoMat promoMats = await DataIntract.getCombinedPromoMat(mobile, pr);

            return promoMats;
        }

    }
}
