using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace CCLUB.API.Helpers
{
    public class GoogleOAuthUtility
    {
        public static string CreateJwtForFirebaseMessaging(int expirationInMinutes = 30)
        {
            // string privateKey = "-----BEGIN PRIVATE KEY----- {private_key field from your service account JSON file} -----END PRIVATE KEY-----\n";

            string privateKey = "-----BEGIN PRIVATE KEY-----\nMIIEvAIBADANBgkqhkiG9w0BAQEFAASCBKYwggSiAgEAAoIBAQDGPgtQ9b4/ryx6\np4ZvJ++nMklh2OdK/P+Yj8XXCd+lO5qdgMsMk/HVnbbjVU+ykmuKolLwT4rFfSxv\n34ZR4AZhxufyGOHvY9rnGzj4Rn2TlHeZrEqvbd7ebZmzqez0xiVC7omNUZOXqB1i\n1UD9WSxeS5/Gus7Shp3mAb0NN+fX+WukDoZzVDEeGcygzZ3EJRDDjapi3o6HuBLk\nEZMAgvJD4QkUHepYS74dTm/2hbsEOWTSzsxrW+FmhVatvKYv2C3BZCs27XyYFkjX\nwNfpesxbip4MRBCAgzQ6JsV0nPn1UawQc/wY9eKcO3Gh+ek9PEZBIgQAUglN9vXu\nqudKZ5D9AgMBAAECggEANoL3D6MTVmWv4GZSdBxSLPKJ9Sr0ps0c53GZYEEpy0Cx\nil/Q9bt0w12j3a0mxh63DZ8HGWd17Eo4PucDA16LwrU0MIEhF3eoyOXWa4bOnxcz\nMAGNY+HdZ+JRYnL2YnRd6KK5Fi/5WrlyoyuqvD+aEK/Q1o+lsYQsxQNzXcAis2M5\nUNUnKk38zaTsyv0cL4ESv8oZrMLCSLGkZ12Xw7I8fPnN/rRwXnCrU/lcBI4sCiwZ\n3CcDIvpgaAlHGp3TEVniIoHe/5mrtLQ1/D8CZRvcb9PRnXWZcf1qtkQYR6XI/5oy\neebo5W/wJ9lmIAuSUx69dxTyZ7gFQSm4C1DfpUlOjQKBgQDvxDwfq002r+u/FHFV\nXSLB7xryMC1xzyrPeB9F+fcGM1kHBKslt0HtFxblTWbTSGd50+splFYrFm1lRXvA\n5AalmSWqhNKKp97lggTsR+GCEw1rYgt4firsj4/bhTKh4vHK4phP6uSw7Q4L3f7u\nr5pqAGEHGeSgLOV/4xSsuoQ/5wKBgQDTqhbmslyJjrqY73I+BgX7zMA0agfod1IN\nhnuRdts+bQjIXSzq+Mk9rJVw69Pntu5mWppJyOxK9HUWYtP1AU+AKwdDk4oV8cBy\n06cry+ZKjrfYxIM+7m40GHHNB8b0p7c6oXVLmuKBgkPxN1IC8F/zuSQQvGap0a/6\noEdNfvSbewKBgGmKR6zpCqP37B3AMeMRjCsxxPq2mkpulrmcdqem0EW6dIXSWEPR\n1wM2Fq341DpMtL+7uNgko4lz5dOeMktGFGbwctQMg2DlZAhCo0gem/VVzaJnFgWE\nBAD9cKWAjDkWXLih5cnH68K1lmlC3uTSB3aBlDQ8AZdALAWPP5qIv44hAoGALOE7\nyd630FL7LcJXrt8IFcPsXTC+TIRAWa3SNZ3GDw5/djyLcacexHz7kt3uKIuZMQq0\n/EAmGh6LVRvPZXvJp5t4BtQZy11fOPm30ImDYvuv7757NbTImTM1rgugG/AT4dKq\nVEWbEWrVjSf1s7nUHpF7HDFWc1uKvNGPTNdGdlECgYB2rZF0q9GRiBqzdayFc5fv\n9NdumY4FVb+leWOnchnd6Iv4GNa4JUhQfigfeuPzvjH7rKbvzKWNy6ozxxfQWLes\nPQKPJ5QpDqR/ZRnJh/uKsuYPo217xwVytX3CVebP1836/xPsTm9WweCkCo/p2nSN\n+82oCEU/NTFReBNnHoa6aw==\n-----END PRIVATE KEY-----\n";

            long unixSeconds = DateTimeOffset.Now.ToUnixTimeSeconds();
            long expirationUnixSeconds = DateTimeOffset.Now.AddMinutes(expirationInMinutes).ToUnixTimeSeconds();
            RSAParameters rsaParameters = DecodeRsaParameters(privateKey);
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("iss", "firebase-adminsdk-13ysb@sayeban-19db6.iam.gserviceaccount.com"),
                    new Claim("scope", "https://www.googleapis.com/auth/firebase.messaging"),
                    new Claim("aud", "https://oauth2.googleapis.com/token"),
                    new Claim("exp", expirationUnixSeconds.ToString()),
                    new Claim("iat", unixSeconds.ToString()),
                }),
                Expires = DateTimeOffset.Now.AddMinutes(expirationInMinutes).DateTime,
                SigningCredentials = new SigningCredentials(new RsaSecurityKey(rsaParameters), SecurityAlgorithms.RsaSha256) // RS256 with Sha hash required by Google OAuth
            };

            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        // Code of DecodeRsaParameters and below helpers methods and classes copied from https://github.com/googleapis/google-api-dotnet-client 
        private static RSAParameters DecodeRsaParameters(string pkcs8PrivateKey)
        {
            if (string.IsNullOrWhiteSpace(pkcs8PrivateKey))
            {
                throw new ArgumentException("Empty PrivateKey");
            }

            const string PrivateKeyPrefix = "-----BEGIN PRIVATE KEY-----";
            const string PrivateKeySuffix = "-----END PRIVATE KEY-----";

            pkcs8PrivateKey = pkcs8PrivateKey.Trim();
            if (!pkcs8PrivateKey.StartsWith(PrivateKeyPrefix) || !pkcs8PrivateKey.EndsWith(PrivateKeySuffix))
            {
                throw new ArgumentException($"PKCS8 data must be contained within '{PrivateKeyPrefix}' and '{PrivateKeySuffix}'.", nameof(pkcs8PrivateKey));
            }

            string base64PrivateKey =
                pkcs8PrivateKey.Substring(PrivateKeyPrefix.Length, pkcs8PrivateKey.Length - PrivateKeyPrefix.Length - PrivateKeySuffix.Length);
            // FromBase64String() ignores whitespace, so further Trim()ing isn't required.
            byte[] pkcs8Bytes = Convert.FromBase64String(base64PrivateKey);

            object ans1 = Asn1.Decode(pkcs8Bytes);
            object[] parameters = (object[])((object[])ans1)[2];

            var rsaParmeters = new RSAParameters
            {
                Modulus = TrimLeadingZeroes((byte[])parameters[1]),
                Exponent = TrimLeadingZeroes((byte[])parameters[2], alignTo8Bytes: false),
                D = TrimLeadingZeroes((byte[])parameters[3]),
                P = TrimLeadingZeroes((byte[])parameters[4]),
                Q = TrimLeadingZeroes((byte[])parameters[5]),
                DP = TrimLeadingZeroes((byte[])parameters[6]),
                DQ = TrimLeadingZeroes((byte[])parameters[7]),
                InverseQ = TrimLeadingZeroes((byte[])parameters[8]),
            };

            return rsaParmeters;
        }

        private static byte[] TrimLeadingZeroes(byte[] bs, bool alignTo8Bytes = true)
        {
            int zeroCount = 0;
            while (zeroCount < bs.Length && bs[zeroCount] == 0) zeroCount += 1;

            int newLength = bs.Length - zeroCount;
            if (alignTo8Bytes)
            {
                int remainder = newLength & 0x07;
                if (remainder != 0)
                {
                    newLength += 8 - remainder;
                }
            }

            if (newLength == bs.Length)
            {
                return bs;
            }

            byte[] result = new byte[newLength];
            if (newLength < bs.Length)
            {
                Buffer.BlockCopy(bs, bs.Length - newLength, result, 0, newLength);
            }
            else
            {
                Buffer.BlockCopy(bs, 0, result, newLength - bs.Length, bs.Length);
            }
            return result;
        }

        private class Asn1
        {
            private enum Tag
            {
                Integer = 2,
                OctetString = 4,
                Null = 5,
                ObjectIdentifier = 6,
                Sequence = 16,
            }

            private class Decoder
            {
                public Decoder(byte[] bytes)
                {
                    _bytes = bytes;
                    _index = 0;
                }

                private byte[] _bytes;
                private int _index;

                public object Decode()
                {
                    Tag tag = ReadTag();
                    switch (tag)
                    {
                        case Tag.Integer:
                            return ReadInteger();
                        case Tag.OctetString:
                            return ReadOctetString();
                        case Tag.Null:
                            return ReadNull();
                        case Tag.ObjectIdentifier:
                            return ReadOid();
                        case Tag.Sequence:
                            return ReadSequence();
                        default:
                            throw new NotSupportedException($"Tag '{tag}' not supported.");
                    }
                }

                private byte NextByte() => _bytes[_index++];

                private byte[] ReadLengthPrefixedBytes()
                {
                    int length = ReadLength();
                    return ReadBytes(length);
                }

                private byte[] ReadInteger() => ReadLengthPrefixedBytes();

                private object ReadOctetString()
                {
                    byte[] bytes = ReadLengthPrefixedBytes();
                    return new Decoder(bytes).Decode();
                }

                private object ReadNull()
                {
                    int length = ReadLength();
                    if (length != 0)
                    {
                        throw new InvalidDataException("Invalid data, Null length must be 0.");
                    }
                    return null;
                }

                private int[] ReadOid()
                {
                    byte[] oidBytes = ReadLengthPrefixedBytes();
                    List<int> result = new List<int>();
                    bool first = true;
                    int index = 0;
                    while (index < oidBytes.Length)
                    {
                        int subId = 0;
                        byte b;
                        do
                        {
                            b = oidBytes[index++];
                            if ((subId & 0xff000000) != 0)
                            {
                                throw new NotSupportedException("Oid subId > 2^31 not supported.");
                            }
                            subId = (subId << 7) | (b & 0x7f);
                        } while ((b & 0x80) != 0);
                        if (first)
                        {
                            first = false;
                            result.Add(subId / 40);
                            result.Add(subId % 40);
                        }
                        else
                        {
                            result.Add(subId);
                        }
                    }
                    return result.ToArray();
                }

                private object[] ReadSequence()
                {
                    int length = ReadLength();
                    int endOffset = _index + length;
                    if (endOffset < 0 || endOffset > _bytes.Length)
                    {
                        throw new InvalidDataException("Invalid sequence, too long.");
                    }
                    List<object> sequence = new List<object>();
                    while (_index < endOffset)
                    {
                        sequence.Add(Decode());
                    }
                    return sequence.ToArray();
                }

                private byte[] ReadBytes(int length)
                {
                    if (length <= 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(length), "length must be positive.");
                    }
                    if (_bytes.Length - length < 0)
                    {
                        throw new ArgumentException("Cannot read past end of buffer.");
                    }
                    byte[] result = new byte[length];
                    Array.Copy(_bytes, _index, result, 0, length);
                    _index += length;
                    return result;
                }

                private Tag ReadTag()
                {
                    byte b = NextByte();
                    int tag = b & 0x1f;
                    if (tag == 0x1f)
                    {
                        // A tag value of 0x1f (31) indicates a tag value of >30 (spec section 8.1.2.4)
                        throw new NotSupportedException("Tags of value > 30 not supported.");
                    }
                    else
                    {
                        return (Tag)tag;
                    }
                }

                private int ReadLength()
                {
                    byte b0 = NextByte();
                    if ((b0 & 0x80) == 0)
                    {
                        return b0;
                    }
                    else
                    {
                        if (b0 == 0xff)
                        {
                            throw new InvalidDataException("Invalid length byte: 0xff");
                        }
                        int byteCount = b0 & 0x7f;
                        if (byteCount == 0)
                        {
                            throw new NotSupportedException("Lengths in Indefinite Form not supported.");
                        }
                        int result = 0;
                        for (int i = 0; i < byteCount; i++)
                        {
                            if ((result & 0xff800000) != 0)
                            {
                                throw new NotSupportedException("Lengths > 2^31 not supported.");
                            }
                            result = (result << 8) | NextByte();
                        }
                        return result;
                    }
                }

            }

            public static object Decode(byte[] bs) => new Decoder(bs).Decode();

        }
    }
}
