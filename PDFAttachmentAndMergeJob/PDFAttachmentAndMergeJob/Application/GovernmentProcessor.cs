using PDFAttachmentAndMergeJob.Infrastructure;
using PDFAttachmentAndMergeJob.Domain;


namespace PDFAttachmentAndMergeJob.Application;

public sealed class GovernmentProcessor

{

    private readonly SqlRepository _repo;

    private readonly FileService _fileService;

    private readonly MorFileNameBuilder _nameBuilder;

    private readonly string _srcRoot;

    private readonly string _dstRoot;

    public GovernmentProcessor(

        SqlRepository repo,

        FileService files,

        MorFileNameBuilder nameBuilder,

        string srcRoot,

        string dstRoot

    )

    {

        _repo = repo;

        _fileService = files;

        _nameBuilder = nameBuilder;

        _srcRoot = srcRoot;

        _dstRoot = dstRoot;

    }

    public async Task RunAsync()

    {

        //var jobs = await _repo.GetGovernmentJobsAsync();

        //Console.WriteLine($"Found {jobs.Count} government jobs.");

        //foreach (var job in jobs)

        //{

        //    Console.WriteLine($"Processing RequirementID = {job.RequirementId}");

        //    string source = Path.Combine(_srcRoot, job.PdfRelativePath.TrimStart('\\'));

        //    string fileName = _nameBuilder.Build(job);

        //    string destination = Path.Combine(_dstRoot, fileName);

        //    _fileService.CopyFile(source, destination);

        //    await _repo.MarkAsSentAsync(job.RequirementId);

        //    await _repo.MarkFileSentAsync(job.FileName);

        //    Console.WriteLine($"Copied → {destination}");

        //}

    }

}
