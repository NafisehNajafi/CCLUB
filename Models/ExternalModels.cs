using Microsoft.Identity.Client;
using System.Collections.Generic;

namespace CCLUB.API.Models
{
    public class ExternalModels
    {

        public class NationalCodeResponse
        {
            public bool success { get; set; }
            public string transactionState { get; set; }

            public string nationalCode { get; set; }

            public string firstName { get; set; }

            public string lastName { get; set; }

            public string fatherName { get; set; }

            public bool alive { get; set; }

            public string birthDate { get; set; }

            public string message { get; set; }
        }

        public class NationalCodeRequest
        {
            public string nationalID { get; set; }
            public string birthDate { get; set; }


        }

 
        public class ShahkarResquest
         {
            public string mobile { get; set; }
            public string nationalID { get; set; }

         }

        public class ShahkarResponse
        {
            public bool success { get; set; }
            public bool isValid { get; set; }
            public string message { get; set; }
        }
        
        public class refreshTokenRequest
        {

            public string refreshAPIkey { get; set; }
        }

    }
}


//{
//    "status": "successed",
//    "description": {
//        "nationalIdentityInquiry": {
//            "transactionState": "SUCCESS",
//            "transactionTime": 1678624519911,
//            "uuid": "aed77621-ad6e-4678-b888-2f8ce416eeaf",
//            "respObject": {
//                "nationalCode": "69836541",
//                "firstName": "امين",
//                "lastName": "ترك زاده",
//                "fatherName": "حسن",
//                "alive": true,
//                "birthDate": "13600411"
//            }
//        },
//        "trackID": "aed77621-ad6e-4678-b888-2f8ce416eeaf",
//        "timeStamp": 1678624520200
//    }
//}

//{
//    "status": "successed",
//    "description": {
//        "shahkarInquiry": {
//            "result": {
//                "isValid": false
//            },
//            "status": "DONE"
//        },
//        "provider": 3,
//        "trackID": "ce08b5df-ec68-42e5-b339-5446d766a599",
//        "timeStamp": 1678623440228
//    }
//}


//{
//    "status": "failed",
//    "description": {
//        "statusCode": 400,
//        "message": "کد ملی صحیح نمی باشد.",
//        "details": [],
//        "timeStamp": 1678605832044
//    }
//}

//{
//    "status": "successed",
//    "description": {
//        "shahkarInquiry": {
//            "result": {
//                "isValid": true
//            },
//            "status": "DONE"
//        },
//        "provider": 3,
//        "trackID": "628a96cd-8c3f-4c4d-8f74-aa07663e0c30",
//        "timeStamp": 1678605418735
//    }
//}


//"status": "successed",
// "description": {
//     "nationalIdentityInquiry": {
//         "transactionState": "SUCCESS",
//         "transactionTime": 1678200719317,
//         "uuid": "23d62da9-f118-4683-9d9d-782e7ba221f5",
//         "respObject": {
//             "nationalCode": "69836541",
//             "firstName": "امين",
//             "lastName": "ترك زاده",
//             "fatherName": "حسن",
//             "alive": true,
//             "birthDate": "13600411"
//         }
//     },
//     "trackID": "a64b9758-4348-4636-ada0-53247467a644",
//     "timeStamp": 1678260702500
// }