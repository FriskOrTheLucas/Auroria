using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace AuroriaResources
{
    public static class Certificates
    {
        // credits to kanvas because this is somewhat based on them
        // I was stumped on this for 2 days straight

         public static string[] domains = {
            "roblox.com",
            "www.roblox.com",
            "api.roblox.com",
            "clientsettings.api.roblox.com",
            "versioncompatibility.api.roblox.com",
            "ephemeralcounters.api.roblox.com",
            "assetgame.roblox.com",
            "analytics.roblox.com",
            "ecsv2.roblox.com",
            "public.ecs.roblox.com",
            "data.roblox.com",
            "wiki.roblox.com",
            "rbxdbg.com",
            "www.rbxdbg.com"
        };

        public static void NewCert(AsymmetricCipherKeyPair pair)
        {
            string cPath = Path.Combine(PathHelper.CertificatesPath, $"AuroriaMainCertificate.pfx");
            X509Store store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            X509Store rootstore = new X509Store(StoreName.Root, StoreLocation.LocalMachine);

            if (File.Exists(cPath))
            {
                return;
            }
            else
            {
                try
                {
                    store.Open(OpenFlags.ReadWrite);
                    rootstore.Open(OpenFlags.ReadWrite);
                    X509Name valuethingy = new X509Name("CN=roblox.com");
                    X509V3CertificateGenerator Cert = new X509V3CertificateGenerator();
                    var SerialNumber = BigInteger.ProbablePrime(120, new SecureRandom());

                    Cert.SetSerialNumber(SerialNumber);
                    Cert.SetNotBefore(DateTime.UtcNow.AddMinutes(-3));
                    Cert.SetNotAfter(DateTime.UtcNow.AddYears(5));
                    Cert.SetIssuerDN(valuethingy);
                    Cert.SetSubjectDN(valuethingy);
                    Cert.SetPublicKey(pair.Public);

                    GeneralName[] names = domains.Select(domain => new GeneralName(GeneralName.DnsName, domain)).ToArray();

                    Cert.AddExtension(X509Extensions.SubjectAlternativeName, false, new GeneralNames(names));
                    Cert.AddExtension(X509Extensions.ExtendedKeyUsage, false, new ExtendedKeyUsage(KeyPurposeID.IdKPClientAuth, KeyPurposeID.IdKPServerAuth));
                    Org.BouncyCastle.X509.X509Certificate ActualCert = Cert.Generate(new Asn1SignatureFactory("SHA256WithRSA", pair.Private, new SecureRandom()));

                    X509Certificate2 certsquared = (new X509Certificate2(DotNetUtilities.ToX509Certificate(ActualCert))
                    {
                        FriendlyName = "Auroria"
                    });

                    // gotta do this bs just for https supporrttttt
                    RsaPrivateCrtKeyParameters privateKey = (RsaPrivateCrtKeyParameters)pair.Private;

                    RSAParameters rsaParams = DotNetUtilities.ToRSAParameters(privateKey);
                    RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(new CspParameters { ProviderType = 24, KeyContainerName = "Auroria_key", Flags = CspProviderFlags.UseMachineKeyStore });
                    rsa.ImportParameters(rsaParams);
                    rsa.PersistKeyInCsp = true;
                    certsquared.PrivateKey = rsa;

                    store.Add(certsquared);
                    // me when internet explorer.
                    rootstore.Add(certsquared);

                    Pkcs12Store pk = new Pkcs12StoreBuilder().Build();
                    string subject = ActualCert.SubjectDN.ToString();
                    X509CertificateEntry entry = new X509CertificateEntry(ActualCert);
                    pk.SetCertificateEntry(subject, entry);
                    pk.SetKeyEntry(subject, new AsymmetricKeyEntry(pair.Private), new X509CertificateEntry[] { entry });
                    using (FileStream stream = File.Create(cPath))
                    {
                        pk.Save(stream, new char[0], new SecureRandom());
                    }
                    BindCerts(certsquared.Thumbprint);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to create cert: " + ex + " please contact a developer.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        public static void GenerateCertificates()
        {
            AsymmetricCipherKeyPair KeyPair;
            if (File.Exists(PathHelper.PrivateCertPem))
            {
                try
                {
                    using (var reader = File.OpenText(PathHelper.PrivateCertPem))
                    {
                        PemReader reader2 = new PemReader(reader);

                        RsaPrivateCrtKeyParameters privateparamaters = (RsaPrivateCrtKeyParameters)PrivateKeyFactory.CreateKey(reader2.ReadPemObject().Content);
                        RsaKeyParameters publicparamaters = new RsaKeyParameters(false, privateparamaters.Modulus, privateparamaters.PublicExponent);

                        KeyPair = new AsymmetricCipherKeyPair(publicparamaters, privateparamaters);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to generate certificates:" + ex + " please report this to a developer.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Failed to generate the certificates because the Data/rsa_private_key.pem directory does not exist! (if you see this, report to a developer.)", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                NewCert(KeyPair);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to generate certificates:" + ex + " please report this to a developer.", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        public static void BindCerts(string CertThumb)
        {
            var os = Environment.OSVersion;
            bool isXp = (os.Platform == PlatformID.Win32NT) && (os.Version.Major == 5) && (os.Version.Minor == 1);

            string Arguments = $"netsh http add sslcert ipport=0.0.0.0:443 certhash={CertThumb} " + "appid={256cbde3-7ab0-4e39-900e-8cb0fd8048c0}";

            if (isXp)
            {
                Arguments = $"httpcfg set ssl -i 0.0.0.0:443 -h {CertThumb}";
            }
            

            try
            {
                Process.Start("CMD.exe", "/c " + Arguments);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Failed to bind certificates: " + ex + " please report this to a developer", "Auroria", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
