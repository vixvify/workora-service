using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Errors;
using Workora.Application.Admin.Factories;
using Workora.Application.Admin.Repositories;
using Workora.Application.Admin.Validation;
using Workora.Domain.Entities;

namespace Workora.Application.Admin.Services;

public sealed class AdminCatalogService(IAdminRepository repository, AdminImageService images, IAdminWriteConflicts conflicts)
{
    public async Task<AdminBranch[]> ListBranchesAsync(CancellationToken ct) =>
        (await repository.ListBranchesAsync(ct)).Select(AdminResponseFactory.FromBranch).ToArray();

    public async Task<AdminBranch> GetBranchAsync(Guid id, CancellationToken ct) =>
        AdminResponseFactory.FromBranch(await repository.FindBranchAsync(id, ct) ?? throw AdminErrors.NotFound());

    public async Task<AdminSpace[]> ListSpacesAsync(Guid? branchId, CancellationToken ct) =>
        (await repository.ListSpacesAsync(branchId, ct)).Select(AdminResponseFactory.FromSpace).ToArray();

    public async Task<AdminSpace> GetSpaceAsync(Guid id, CancellationToken ct) =>
        AdminResponseFactory.FromSpace(await repository.FindSpaceAsync(id, ct) ?? throw AdminErrors.NotFound());

    public async Task<AdminBranch> SaveBranchAsync(Guid? id, BranchInput input, byte[]? image, string? contentType, CancellationToken ct)
    {
        AdminCatalogSchema.Validate(input);
        var branch = id is { } branchId
            ? await repository.FindBranchAsync(branchId, ct) ?? throw AdminErrors.NotFound()
            : new Branch { Name = input.Name, Address = input.Address };
        var expected = CheckRevision(id, input.UpdatedAt, branch.UpdatedAt);
        var previousImage = branch.ImageUrl;
        var uploaded = await PrepareImageAsync(image, contentType, input.RemoveImage, ct);

        branch.Name = input.Name.Trim();
        branch.Address = input.Address.Trim();
        branch.District = input.District?.Trim();
        branch.Transit = input.Transit?.Trim();
        branch.Description = input.Description?.Trim();
        branch.Latitude = input.Latitude;
        branch.Longitude = input.Longitude;
        branch.OpenTime = input.OpenTime;
        branch.CloseTime = input.CloseTime;
        branch.IsActive = input.IsActive;
        branch.ImageAlt = input.ImageAlt?.Trim();
        branch.ImageUrl = input.RemoveImage ? null : uploaded ?? previousImage;

        await SaveAsync(expected is { } revision
            ? () => repository.UpdateBranchAsync(branch, revision, ct)
            : () => repository.AddBranchAsync(branch, ct), uploaded, ct);
        if (branch.ImageUrl != previousImage) await images.DeleteOwnedAsync(previousImage);

        return AdminResponseFactory.FromBranch(branch);
    }

    public async Task<AdminSpace> SaveSpaceAsync(Guid? id, SpaceInput input, byte[]? image, string? contentType, CancellationToken ct)
    {
        AdminCatalogSchema.Validate(input);
        var branch = await repository.FindBranchAsync(input.BranchId, ct) ?? throw AdminErrors.NotFound();
        var space = id is { } spaceId
            ? await repository.FindSpaceAsync(spaceId, ct) ?? throw AdminErrors.NotFound()
            : new Space { Name = input.Name };
        var expected = CheckRevision(id, input.UpdatedAt, space.UpdatedAt);
        if (id.HasValue && space.BranchId != input.BranchId)
            throw AdminErrors.InvalidInput("An existing space cannot move to another branch.");

        var previousImage = space.ImageUrl;
        var uploaded = await PrepareImageAsync(image, contentType, input.RemoveImage, ct);
        space.BranchId = branch.Id;
        space.Name = input.Name.Trim();
        space.Description = input.Description?.Trim();
        space.Type = input.Type;
        space.Floor = input.Floor;
        space.Capacity = input.Capacity;
        space.HourlyRate = input.HourlyRate;
        space.Amenities = input.Amenities?.Select(value => value.Trim()).Distinct().ToArray() ?? [];
        space.Status = input.Status;
        space.ImageAlt = input.ImageAlt?.Trim();
        space.ImageUrl = input.RemoveImage ? null : uploaded ?? previousImage;

        await SaveAsync(expected is { } revision
            ? () => repository.UpdateSpaceAsync(space, revision, ct)
            : () => repository.AddSpaceAsync(space, ct), uploaded, ct);
        if (space.ImageUrl != previousImage) await images.DeleteOwnedAsync(previousImage);

        space.Branch = branch;
        return AdminResponseFactory.FromSpace(space);
    }

    private async Task<string?> PrepareImageAsync(byte[]? image, string? contentType, bool removeImage, CancellationToken ct)
    {
        if (image is null) return null;
        if (removeImage) throw AdminErrors.InvalidInput("Choose either a replacement image or removal.");
        return await images.UploadAsync(image, contentType, ct);
    }

    private async Task SaveAsync(Func<Task> save, string? uploaded, CancellationToken ct)
    {
        try { await save(); }
        catch (Exception error) when (!ct.IsCancellationRequested && conflicts.IsStaleUpdate(error))
        {
            await images.DeleteOwnedAsync(uploaded);
            throw AdminErrors.Changed();
        }
        catch (Exception error) when (!ct.IsCancellationRequested && conflicts.IsDuplicateSpace(error))
        {
            await images.DeleteOwnedAsync(uploaded);
            throw AdminErrors.DuplicateSpace();
        }
        catch (Exception error) when (!ct.IsCancellationRequested && conflicts.IsMissingBranch(error))
        {
            await images.DeleteOwnedAsync(uploaded);
            throw AdminErrors.NotFound();
        }
    }

    private static DateTime? CheckRevision(Guid? id, DateTime? submitted, DateTime actual)
    {
        if (id is null) return null;
        var revision = AdminCatalogSchema.RequireRevision(submitted);
        return revision == actual ? revision : throw AdminErrors.Changed();
    }
}
