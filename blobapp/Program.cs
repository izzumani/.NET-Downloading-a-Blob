using Azure.Storage.Blobs;

string connectionString="<your_connection_string>";

BlobServiceClient blobServiceClient=new BlobServiceClient(connectionString);

string containerName="scripts";
string fileName="01.sql";
string path=@"C:\tmp4\01.sql";

BlobContainerClient blobContainerClient=blobServiceClient.GetBlobContainerClient(containerName);
BlobClient blobClient=blobContainerClient.GetBlobClient(fileName);

await blobClient.DownloadToAsync(path);

Console.WriteLine("Download operation is complete");