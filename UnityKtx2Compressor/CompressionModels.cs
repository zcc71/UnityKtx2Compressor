using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace UnityKtx2Compressor
{
    internal enum EncodeMode
    {
        Etc1s,
        Uastc
    }

    internal sealed class CompressionOptions
    {
        public string ToktxExecutablePath { get; set; }

        public string SourceDirectory { get; set; }

        public string OutputDirectory { get; set; }

        public EncodeMode Mode { get; set; }

        public int Etc1sQualityLevel { get; set; }

        public decimal UastcRdoLevel { get; set; }

        public bool GenerateMipmaps { get; set; }

        public bool ForceRebuild { get; set; }

        public bool WriteManifest { get; set; }

        public int MaxParallelism { get; set; }

        public int RetryCount { get; set; }

        public bool WriteFailureList { get; set; }
    }

    [DataContract]
    internal sealed class UserSettings
    {
        [DataMember]
        public string ToktxExecutablePath { get; set; }

        [DataMember]
        public string SourceDirectory { get; set; }

        [DataMember]
        public string OutputDirectory { get; set; }

        [DataMember]
        public int EncodeModeIndex { get; set; }

        [DataMember]
        public int Etc1sQualityLevel { get; set; }

        [DataMember]
        public decimal UastcRdoLevel { get; set; }

        [DataMember]
        public bool GenerateMipmaps { get; set; }

        [DataMember]
        public bool ForceRebuild { get; set; }

        [DataMember]
        public bool WriteManifest { get; set; }

        [DataMember]
        public int MaxParallelism { get; set; }

        [DataMember]
        public int RetryCount { get; set; }

        [DataMember]
        public bool WriteFailureList { get; set; }

        [DataMember]
        public string LanguageCode { get; set; }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            EncodeModeIndex = 0;
            Etc1sQualityLevel = 128;
            UastcRdoLevel = 1.50M;
            GenerateMipmaps = true;
            ForceRebuild = false;
            WriteManifest = true;
            MaxParallelism = Math.Max(1, Math.Min(Environment.ProcessorCount, 8));
            RetryCount = 1;
            WriteFailureList = true;
            LanguageCode = "zh-CN";
        }
    }

    internal enum FileCompressionStatus
    {
        Success,
        Failed,
        Skipped
    }

    internal sealed class FileCompressionResult
    {
        public FileCompressionStatus Status { get; set; }

        public ManifestEntry ManifestEntry { get; set; }

        public FailedCompressionEntry FailedEntry { get; set; }

        public string Message { get; set; }
    }

    internal sealed class ManifestEntry
    {
        public string InputRelativePath { get; set; }

        public string OutputRelativePath { get; set; }
    }

    internal sealed class FailedCompressionEntry
    {
        public string InputRelativePath { get; set; }

        public string OutputRelativePath { get; set; }

        public string ErrorMessage { get; set; }
    }

    internal sealed class CompressionUpdate
    {
        public int Completed { get; set; }

        public int Total { get; set; }

        public int SuccessCount { get; set; }

        public int FailedCount { get; set; }

        public int SkippedCount { get; set; }

        public string Message { get; set; }
    }

    internal sealed class CompressionSummary
    {
        public int Total { get; set; }

        public int SuccessCount { get; set; }

        public int FailedCount { get; set; }

        public int SkippedCount { get; set; }

        public TimeSpan Duration { get; set; }

        public List<ManifestEntry> ManifestEntries { get; set; }

        public List<FailedCompressionEntry> FailedEntries { get; set; }
    }

    internal sealed class ProcessRunResult
    {
        public int ExitCode { get; set; }

        public string Output { get; set; }
    }
}
