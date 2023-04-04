using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using CClub.API.Models;
using CCLUB.API.Helpers;
using CCLUB.API.Logic;
using fastJSON;
using Ganss.XSS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Primitives;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CCLUB.API.Controllers
{
    [Authorize(Policy = "ShouldNotBlocked")]
    [ApiController]
    [Route("/api/[controller]")]
    public class profileController : ControllerBase
    {


        [Authorize]
        [HttpPost("getdata/{type}", Name = "GetData")]
        public IActionResult Post(int type)
        {
            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
           
            //string mobile = "09125608740";

            var dt = DataIntract.GetProfile(mobile, type == 1 ? Models.Enum.ProfileType.General : (type == 2 ? Models.Enum.ProfileType.Contact : Models.Enum.ProfileType.Preview));

            return Content(JsonSerializer.Serialize(dt));



        }




        [Authorize]
        [HttpPost("get-profile-preview", Name = "GetProfilePreview")]
        public IActionResult GetProfilePreview()
        {
            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //string mobile = "09125608740";

            var dt = DataIntract.GetProfilePreview(mobile);

            return Content(JsonSerializer.Serialize(dt));

        }

        #region profileV2

        [Authorize]
        [HttpPost("get-profile", Name = "GetProfile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                //string mobile = "09125608740";

                List<KeyDataV2> profileList = await DataIntract.GetProfile(mobile);

                //   return Content(JsonSerializer.Serialize(dt));



                return Content(JSON.ToJSON(new ResultMessage<List<KeyDataV2>> { Success = true, Data = profileList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }


        }

        #endregion


        [Authorize]
        [HttpPost("request-edit", Name = "RequestEdit")]
        public IActionResult Post([FromBody] SetKeyData keydata)
        {
            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //string mobile = "09125608740";

            //  bool r = DataIntract.SetProfile(mobile, keydata.keyName, keydata.keyData, keydata.keyID);
            ResultMessage r = DataIntract.SetProfile(mobile, keydata.keyName, keydata.keyData, keydata.keyID);

            if (r.Success)
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "در حال بررسی", ResultCode = 10 }));
            else
                return Content(JsonSerializer.Serialize(r));
            //  return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "خطا در ثبت اطلاعات", ResultCode = -10 }));



        }

        [Authorize]
        [HttpPost("save-edited-profile", Name = "SaveEditedProfile")]
        public IActionResult SaveEditedProfile([FromBody] IEnumerable<KeyDataV2> keydata)
        {
          
            try
            {
                JsonSerializerOptions jso = new JsonSerializerOptions();
                jso.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

                if (keydata.ToList().Count < 1) return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "ثبت گرید", ResultCode = 10 }));

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                //string mobile = "09125608740";
                ResultMessage r = DataIntract.SetProfile(mobile, JsonSerializer.Serialize(keydata, jso));
                //  bool r = DataIntract.SetProfile(mobile, keydata.keyName, keydata.keyData, keydata.keyID);
                //ResultMessage r = DataIntract.SetProfile(mobile, keydata.keyName, keydata.keyData, keydata.keyID);
                if (r.Success)
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "پروفایل با موفقیت ارسال شد.", ResultCode = 10 }));
                else
                    //  return Content(JsonSerializer.Serialize(r));
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = r.Message, ResultCode = keydata.FirstOrDefault().key }));

            }

            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }


        }


        [Authorize]
        [HttpPost("upload-doc", Name = "UploadDoc")]
        public IActionResult UploadFile([FromForm(Name = "formFile")] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "فایل معتبر نمی باشد", ResultCode = -1 }));

            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


            //Getting FileName
            var fileName = Path.GetFileName(file.FileName);
            //Getting file Extension
            var fileExtension = Path.GetExtension(fileName);
            // concatenating  FileName + FileExtension
            var newFileName = String.Concat(Convert.ToString(Guid.NewGuid()), fileExtension);

            DBFile objfile = new DBFile()
            {
                Name = newFileName,
                FileType = fileExtension,
                CreatedOn = DateTime.Now,
                Owner = mobile,
                Length = file.Length

            };


            using (var target = new MemoryStream())
            {
                file.CopyTo(target);
                objfile.DataFile = target.ToArray();
            }
           //byte[] imgByte= ImageProcessor.CompressByImageAlg(70, objfile.DataFile);

           // objfile.DataFile = imgByte;

            int uniqueFileID = DataIntract.SaveFileToDB(objfile);
            // int uniqueFileID = DataIntract.SaveFileToDB(objfile);

            //string prefix = mobile + "_D_"+ DateTime.Now.ToString("yyyyMMdd_HHmmss_R")+"_" + (int)Utilities.GetRandomNumber(111, 999);
            //string fileName = prefix +"_" + file.FileName;

            //var path = Path.Combine(Directory.GetCurrentDirectory(), "DocStore",fileName);


            //using (var stream = new FileStream(path, FileMode.Create))
            //{
            //    await file.CopyToAsync(stream);
            //}

            if (uniqueFileID > 0) // && DataIntract.SetProfile(mobile, "DocPath", uniqueFileID.ToString(), 12).Success)
            {

                return Content(JsonSerializer.Serialize(new ResultMessage<FileRefModel>()
                { Success = true, Message = file.Length.ToString(),Data = new FileRefModel{FileRef= uniqueFileID } ,ResultCode = uniqueFileID }));
            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در بارگزاری فایل", ResultCode = -1 }));
            }

            // return RedirectToAction("Files");
        }

        [Authorize]
        [HttpPost("get-last-doc/{keyName}")]
        public async Task<IActionResult> GetLastDoc(string keyName)
        {

            int FileID = 0;

            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            var r = await DataIntract.GetProfile(mobile);
          var rec=  r.ToList().Where(x => x.keyName == "DocPath").FirstOrDefault();
            if (keyName.Length > 0 && rec.keyData.Length > 0 && int.TryParse(rec.keyData, out FileID))
            {
                // var path = Path.Combine(Directory.GetCurrentDirectory(), "DocStore", rec.keyData);
                //  Byte[] b = System.IO.File.ReadAllBytes(@"E:\\Test.jpg");   // You can use your own method over here.         

                // return File(b, "image/jpeg");
                return Content(DataIntract.ToBase64ImageString(DataIntract.GetFileFromDB(FileID, mobile).DataFile));

            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در دریافت فایل", ResultCode = 10 }));
            }

        }

        [Authorize]
        [HttpPost("get-doc/{keyName}/{keyData}")]
        public IActionResult GetDoc(string keyName, string keyData)
        {

            int FileID = 0;

            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //var rec = DataIntract.GetProfile(mobile).ToList().Where(x => x.keyName == "DocPath").FirstOrDefault();
            if (keyName.Length > 0 && keyData.Length > 0 && int.TryParse(keyData, out FileID))
            {
                // var path = Path.Combine(Directory.GetCurrentDirectory(), "DocStore", rec.keyData);
                //  Byte[] b = System.IO.File.ReadAllBytes(@"E:\\Test.jpg");   // You can use your own method over here.         

                // return File(b, "image/jpeg");
                return Content(DataIntract.ToBase64ImageString(DataIntract.GetFileFromDB(FileID, mobile).DataFile));

            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در دریافت فایل", ResultCode = 10 }));
            }

        }

        [Authorize]
        [HttpPost("set-verified", Name = "SetVerified")]
        public IActionResult SetVerified()
        {
            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //string mobile = "09125608740";

            bool i = DataIntract.SetVerified(mobile);

            if (i)
            {

                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "پروفایل با موفقیت ارسال شد", ResultCode = 10 }));
            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در ارسال پروفایل", ResultCode = -10 }));
            }


        }


        [Authorize]
        [HttpPost("get-verified", Name = "GetVerified")]
        public IActionResult GetVerified()
        {
            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //string mobile = "09125608740";

            bool i = DataIntract.GetVerified(mobile);

            if (i)
            {

                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "پروفایل قبلاً ارسال شده است", ResultCode = 10 }));
            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "پروفایل ارسال نشده است", ResultCode = -10 }));
            }


        }



        //[HttpPost("upload-doc")]
        //public async  Task<IActionResult> Post( [FromForm(Name = "NationalCode")]IFormFile file)
        //{
        //    if (file != null)
        //    {
        //        byte[] fileBytes;
        //        using (var memoryStream = new MemoryStream())
        //        {
        //            await file.CopyToAsync(memoryStream);
        //            fileBytes = memoryStream.ToArray();
        //        }

        //        var filename = file.FileName;
        //        var contentType = file.ContentType;

        //        // SaveFileToDatabase(id, fileBytes, filename, contentType);
        //    }
        //    return Ok();
        //}



        // upload file(s) to server that palce under path: rootDirectory/subDirectory
        //[HttpPost("upload")]
        //public IActionResult UploadFile([FromForm(Name = "files")] List<IFormFile> files)
        //{
        //    try
        //    {
        //        string subDirectory;
        //        _fileService.SaveFile(files, subDirectory);

        //        return Ok(new { files.Count, Size = FileService.SizeConverter(files.Sum(f => f.Length)) });
        //    }
        //    catch (Exception exception)
        //    {
        //        return BadRequest($"Error: {exception.Message}");
        //    }
        //}


    }
}
