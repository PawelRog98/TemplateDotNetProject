namespace TemplateDotNetProject.Domain.Interfaces;

public interface IPermissionsSynchronizer
{
    Task Synchronize(CancellationToken cancellationToken);
}
