using Amazon.S3;
using Amazon.S3.Transfer;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = null; // Unlimited upload size for kestrel
});


builder.Services.AddSingleton<IAmazonS3>(sp =>
{
    var config = new AmazonS3Config
    {
        ServiceURL = "http://localhost:9000", // RustFS endpoint
        ForcePathStyle = true,
        UseHttp = true,
    };
    
    return new AmazonS3Client("dev_admin", "dev_password_123", config);
});

var app = builder.Build();

// Endpoint that fails with default checksum validation
app.MapPost("/upload-with-checksum", async (HttpRequest request, IAmazonS3 s3Client) =>
{
    try
    {
        var form = await request.ReadFormAsync();
        var file = form.Files["file"];
        
        if (file == null || file.Length == 0)
            return Results.BadRequest("No file uploaded");

        Console.WriteLine($"Uploading file: {file.FileName}, Size: {file.Length}");
        
        var transferUtility = new TransferUtility(s3Client);
        
        using var stream = file.OpenReadStream();
        
        await transferUtility.UploadAsync(new TransferUtilityUploadRequest
        {
            BucketName = "test-bucket",
            Key = $"with-checksum-{file.FileName}",
            InputStream = stream,
            ContentType = file.ContentType,
        });
        
        return Results.Ok($"Upload succeeded with checksum validation: {file.FileName}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex}");
        return Results.Problem($"Upload failed: {ex.Message}");
    }
});

// Endpoint that works with checksum validation disabled
app.MapPost("/upload-without-checksum", async (HttpRequest request, IAmazonS3 s3Client) =>
{
    try
    {
        var form = await request.ReadFormAsync();
        var file = form.Files["file"];
        
        if (file == null || file.Length == 0)
            return Results.BadRequest("No file uploaded");

        Console.WriteLine($"Uploading file: {file.FileName}, Size: {file.Length}");
        
        var transferUtility = new TransferUtility(s3Client);
        
        using var stream = file.OpenReadStream();
        
        await transferUtility.UploadAsync(new TransferUtilityUploadRequest
        {
            BucketName = "test-bucket",
            Key = $"without-checksum-{file.FileName}",
            InputStream = stream,
            ContentType = file.ContentType,
            DisableDefaultChecksumValidation = true,
        });
        
        return Results.Ok($"Upload succeeded without checksum validation: {file.FileName}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex}");
        return Results.Problem($"Upload failed: {ex.Message}");
    }
});

app.Run();