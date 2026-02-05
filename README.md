
# RustFS Multipart Upload Checksum Validation Bug

Minimal reproducible example for RustFS bug where multipart uploads fail when checksum validation is enabled, despite the file being uploaded correctly.

## Issue

When using AWS SDK's `TransferUtility` with default checksum validation enabled, RustFS returns error:
```
One or more of the specified parts could not be found. The part may not have been uploaded, 
or the specified entity tag may not match the part's entity tag.
```

## Reproduction Steps

### 1. Start RustFS
```bash
docker-compose up -d
```

### 2. Run the test application
```bash
cd RustFsRepro
dotnet run
```

### 3. Test with checksum validation
```bash
curl -X POST http://localhost:5025/upload-with-checksum \
  -F "file=@test-file.png"
```

**Result:** 
```json
{"detail":"Upload failed: One or more of the specified parts could not be found..."}
```

### 4. Test without checksum validation
```bash
curl -X POST http://localhost:5025/upload-without-checksum \
  -F "file=@test-file.png"
```

**Result:**
```json
"Upload succeeded without checksum validation: test-file.png"
```

### 5. Verify file integrity
Download and verify both files have correct hash:
```bash
sha256sum test-file.png
sha256sum without-checksum-test-file.png
```

![Visual representation](image.png)