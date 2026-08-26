[[vk::binding(0, 1)]]
RWStructuredBuffer<uint> Data : register(u0, space1);

[numthreads(4, 1, 1)]
void main(uint3 id : SV_DispatchThreadID)
{
    Data[id.x] *= 2;
}