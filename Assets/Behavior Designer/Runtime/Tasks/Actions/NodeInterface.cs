public interface NodeInterface
{
    // このノードの残り時間を返す
    float Duration();
    // このノードの開始時間を返す
    float StartTime();
    void ResetStatus();
}
