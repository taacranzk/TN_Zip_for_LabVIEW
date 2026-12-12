using System;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace TNZipforLabVIEW
{
    //====================================================================
    /// <summary>
    /// SharpZipLibを利用して、パスワード付きzipファイルの作成と解凍を行うクラス。
    /// MITライセンスのSharpZipLibを利用しているため、ソースを公開せずに利用可能。
    /// SharpZipLib GitHub：https://github.com/icsharpcode/SharpZipLib
    /// </summary>
    //====================================================================
    public class ZipwithPasswordforLabVIEW
    {
        #region バージョン取得
        /// <summary>
        /// バージョンを出力する。
        /// </summary>
        /// <returns>
        /// バージョン番号
        /// </returns>
        public static string Version()
        {
            return "0.1.0";
        }

        #endregion

        #region パスワード付きzipファイルの作成
        /// <summary>
        /// zipファイルをパスワード付きで作成する。
        /// </summary>
        /// <param name="sourceFolder">zipにするフォルダ</param>
        /// <param name="targetZipPath">作成するzipファイルのフルパス</param>
        /// <param name="password">パスワード</param>
        /// <exception cref="ArgumentException">
        /// sourceFolder、targetZipPath、passwordのいずれかがnullまたは空文字の場合にエラーを出力。
        /// </exception>
        /// <exception cref="DirectoryNotFoundException">
        /// sourceFolderが存在しない場合にエラーを出力。
        /// </exception>
        public static void CreateZipwithPassword(string sourceFolder, string targetZipPath, string password)
        {
            if (string.IsNullOrWhiteSpace(sourceFolder))
            {
                throw new ArgumentException("Source folder must be specified.", nameof(sourceFolder));
            }

            if (string.IsNullOrWhiteSpace(targetZipPath))
            {
                throw new ArgumentException("Target ZIP path must be specified.", nameof(targetZipPath));
            }

            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Password must be specified.", nameof(password));
            }

            if (!Directory.Exists(sourceFolder))
            {
                throw new DirectoryNotFoundException("Source folder does not exist: " + sourceFolder);
            }

            var fastZip = new FastZip
            {
                Password = password
            };
            fastZip.CreateZip(targetZipPath, sourceFolder, true, null);
        }
        #endregion

        #region パスワード付きzipファイルの解凍

        /// <summary>
        /// パスワード付きzipファイルを解凍する。
        /// </summary>
        /// <param name="ZipPath">解凍するzipファイルのフルパス</param>
        /// <param name="targetFolder">解凍先フォルダ</param>
        /// <param name="password">パスワード</param>
        /// <returns>
        /// 解凍成功なら0、パスワードが違う場合は1、それ以外のエラーは-1を返す。
        /// </returns> 
        /// <exception cref="ArgumentException">
        /// ZipPath、targetFolder、passwordのいずれかがnullまたは空文字の場合にエラーを出力。
        /// </exception>
        /// <exception cref="DirectoryNotFoundException">
        /// targetFolderが存在しない場合にエラーを出力。
        /// </exception>

        public static int ExtractZipwithPassword(string ZipPath, string targetFolder, string password)
        {
            string temporaryFolder = null;
            var result = -1;

            try
            {
                if (string.IsNullOrWhiteSpace(ZipPath) ||
                    string.IsNullOrWhiteSpace(targetFolder) ||
                    string.IsNullOrEmpty(password) ||
                    !File.Exists(ZipPath))
                {
                    return -1;
                }

                var fullTargetFolder = Path.GetFullPath(targetFolder);
                if (Directory.Exists(fullTargetFolder) || File.Exists(fullTargetFolder))
                {
                    return -1;
                }

                var parentFolder = Path.GetDirectoryName(fullTargetFolder);
                if (string.IsNullOrEmpty(parentFolder))
                {
                    return -1;
                }

                Directory.CreateDirectory(parentFolder);
                temporaryFolder = Path.Combine(
                    parentFolder,
                    "." + Path.GetFileName(fullTargetFolder) + "." + Guid.NewGuid().ToString("N") + ".extracting");
                Directory.CreateDirectory(temporaryFolder);

                var fastZip = new FastZip
                {
                    Password = password
                };
                fastZip.ExtractZip(
                    ZipPath,
                    temporaryFolder,
                    FastZip.Overwrite.Always,
                    null,
                    null,
                    null,
                    false,
                    false);

                Directory.Move(temporaryFolder, fullTargetFolder);
                temporaryFolder = null;
                result = 0;
            }
            catch (ZipException ex)
            {
                result = ex.Message.IndexOf("password", StringComparison.OrdinalIgnoreCase) >= 0 ? 1 : -1;
            }
            catch
            {
                result = -1;
            }

            if (temporaryFolder != null && Directory.Exists(temporaryFolder))
            {
                try
                {
                    Directory.Delete(temporaryFolder, true);
                }
                catch
                {
                    return -1;
                }
            }

            return result;
        }
        #endregion

    }
}
