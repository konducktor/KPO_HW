namespace FileStoring.Models;

public class ArtifactContent
{
    public ArtifactContent(Artifact artifact, Stream content)
    {
        Artifact = artifact;
        Content = content;
    }


    public Artifact Artifact { get; }

    public Stream Content { get; }
}
