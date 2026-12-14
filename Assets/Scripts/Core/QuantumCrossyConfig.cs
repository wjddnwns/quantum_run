using UnityEngine;

namespace QuantumCrossy.Core
{
    /// <summary>
    /// 인스펙터에서 바로 바꾸는 튜닝 값. 씬의 QuantumCrossy 오브젝트에 붙어 있다.
    /// </summary>
    public sealed class QuantumCrossyConfig : MonoBehaviour
    {
        [Header("격자")]
        [Tooltip("한 칸의 월드 크기")]
        public float cellSize = 1f;

        [Tooltip("좌우로 갈 수 있는 칸 수. 5면 x는 -5~5")]
        public int playHalfWidth = 5;

        [Tooltip("입자 충돌 반경. 판과의 판정에도 이 구체를 쓴다")]
        public float playerRadius = 0.26f;

        [Tooltip("입자가 바닥에 닿아 있을 때의 중심 높이")]
        public float playerBaseY = 0.3f;

        [Header("홉")]
        [Tooltip("한 칸 이동에 걸리는 시간(초)")]
        public float hopDuration = 0.26f;

        [Tooltip("홉 높이. 판보다 낮아서 이 높이로는 판을 넘지 못한다")]
        public float hopHeight = 0.42f;

        [Tooltip("게이트 주기(판이 같은 지점을 지나는 간격)와 히트 구간(2 × 홉 시간) 사이의 여유시간(초). 홉 시간은 (주기 − 여유) / 2 가 되도록 줄어든다")]
        public float hopSlackSeconds = 0.05f;

        [Tooltip("홉 시간의 하한(초)")]
        public float hopMinDurationSeconds = 0.05f;

        [Header("측정 게이트")]
        [Tooltip("0행에서의 게이트 속도")]
        public float gateSpeedStart = 0.5f;
        [Tooltip("게이트 속도의 극한값. 행이 아무리 멀어져도 이 값에 점점 가까워지기만 한다")]
        public float gateSpeedLimit = 13f;
        [Range(0.1f, 50f)]
        [Tooltip("행마다 극한값까지 남은 차이의 몇 %를 줄이는지. 클수록 빨리 도달한다")]
        public float gateSpeedRampPercent = 1.1f;
        [Tooltip("판이 움직이는 방향(X)의 두께")]
        public float gateThickness = 0.14f;

        [Tooltip("판의 높이. 홉보다 높아서 뛰어서 넘지 못한다")]
        public float gateHeight = 0.78f;

        [Tooltip("레인을 막는 방향(Z)의 너비")]
        public float gateDepth = 0.86f;
        public float gateTravelHalf = 12f;

        [Tooltip("이보다 바깥의 게이트는 숨긴다. 반대편으로 옮기는 지점(gateTravelHalf)보다 안쪽이어야 한다")]
        public float gateVisibleHalf = 7.5f;
        [Range(0f, 50f)]
        [Tooltip("게이트 속도 랜덤폭(±%). 레인마다 한 번 뽑는다")]
        public float gateSpeedJitterPercent = 10f;
        [Tooltip("시작 속도에서의 게이트 간격(월드 단위). 속도가 빨라지면 이 값 × 시작속도 / 현재속도로 줄어든다")]
        public float gateGapStart = 37f;
        [Tooltip("게이트 사이 최소 시간 간격(초). 간격 = 이 값 × 현재 속도 아래로는 줄지 않는다. 랜덤폭이 최대일 때도 판 주기가 2 × hopDuration(히트 구간)보다 짧으면 레인을 깰 수 없다")]
        public float gateGapMinSeconds = 0.185f;
        [Range(0f, 100f)]
        [Tooltip("간격 랜덤폭(±%)의 시작값(시작 속도일 때)")]
        public float gateGapJitterStartPercent = 30f;
        [Range(0f, 100f)]
        [Tooltip("간격 랜덤폭(±%)의 끝값(극한 속도일 때)")]
        public float gateGapJitterEndPercent = 15f;

        [Header("월드 생성")]
        public int minRow = -2;
        [Tooltip("이 행 번호 미만은 항상 안전한 칸")]
        public int safeStartRows = 5;
        public int aheadRows = 16;
        public int behindRows = 7;
        [Range(0f, 1f)]
        [Tooltip("안전 구간 이후, 게이트 레인이 나올 확률")]
        public float gateLaneWeight = 0.58f;
        public int maxConsecutiveGateLanes = 2;

        [Range(0f, 1f)]
        [Tooltip("안전 레인 한 줄에 광자가 하나 나올 확률")]
        public float photonRowChance = 0.14f;

        [Range(0f, 1f)]
        [Tooltip("그 광자가 진행 축을 벗어나 옆에 나올 확률")]
        public float photonLateralChance = 0.05f;

        [Tooltip("옆으로 나갈 때 최대 몇 칸까지. 1이면 바로 옆 칸만")]
        public int photonLateralReach = 1;

        [Tooltip("광자 중심과의 수평 거리가 이하면 획득. 높이와 물리 트리거에 의존하지 않는다")]
        public float photonPickupRadius = 0.45f;

        [Header("확률 / 점수")]
        [Tooltip("광자 하나가 고득점 쪽으로 분포를 기울이는 세기")]
        public float betaPerPhoton = 0.16f;

        [Tooltip("이 배수 이상인 상태를 고득점으로 친다. 기본 20 = 높음·전설")]
        public float highScoreMinScale = 20f;

        [Tooltip("측정 점수 = 상태 배수 × 진행 칸 × 이 값")]
        public float scorePerDistance = 1f;

        [Header("카메라")]
        public float portraitBack = 7.6f;
        public float portraitSide = 2.5f;
        public float portraitFov = 48f;
        public float landscapeBack = 9.6f;
        public float landscapeSide = 3.3f;
        public float landscapeFov = 42f;
        [Tooltip("지면 기준 카메라 하향 각도(도)")]
        public float cameraPitch = 50f;
        public float cameraSmoothTime = 0.14f;
        public float portraitAspect = 0.5625f;
        public float landscapeAspect = 1.7778f;

        [Header("입력")]
        [Tooltip("스와이프로 인정할 최소 이동(픽셀, dpi 160 기준)")]
        public float swipeThresholdPixels = 36f;

        void Awake()
        {
            Repair();
        }

        /// <summary>
        /// 0 = 시작, 1 = 극한. 행이 늘수록 1에 가까워진다.
        /// </summary>
        public float GateProgress(int row)
        {
            float r = gateSpeedRampPercent / 100f;
            return 1f - Mathf.Pow(1f - r, Mathf.Max(0, row));
        }

        public float GateSpeedAtRow(int row)
        {
            return gateSpeedStart + (gateSpeedLimit - gateSpeedStart) * GateProgress(row);
        }

        /// <summary>
        /// 같은 지점을 지나는 판 간격(초). 판 간격 = max(시작간격 × 시작속도 / 속도, 최소시간) 을 속도로 나눈 값.
        /// </summary>
        public float GatePeriodAt(int row)
        {
            float v = GateSpeedAtRow(row);
            float gapInTime = Mathf.Max(gateGapStart * gateSpeedStart / v, gateGapMinSeconds * v);
            float span = gateTravelHalf * 2f;
            return Mathf.Min(gapInTime, span) / v;
        }

        /// <summary>
        /// 이 행으로 들어가는 홉의 시간(초). 판 주기 − 여유 = 2 × 홉 시간이 되도록 줄이고, 기본값을 넘지 않는다.
        /// </summary>
        public float HopDurationAtRow(int row)
        {
            float a = (GatePeriodAt(row) - hopSlackSeconds) * 0.5f;
            return Mathf.Clamp(a, hopMinDurationSeconds, hopDuration);
        }

        /// <summary>
        /// 직렬화 누락으로 0이 들어온 경우 플레이가 가능하게 기본값을 채운다.
        /// </summary>
        public void Repair()
        {
            if (cellSize < 0.1f) cellSize = 1f;
            if (playHalfWidth < 1) playHalfWidth = 5;
            if (playerRadius < 0.05f) playerRadius = 0.26f;
            if (playerBaseY < 0.05f) playerBaseY = 0.3f;
            if (hopDuration < 0.05f) hopDuration = 0.26f;
            if (hopHeight < 0.05f) hopHeight = 0.42f;
            if (hopSlackSeconds < 0f) hopSlackSeconds = 0.05f;
            if (hopMinDurationSeconds < 0.02f) hopMinDurationSeconds = 0.05f;
            if (gateSpeedStart < 0.1f) gateSpeedStart = 0.5f;
            if (gateSpeedLimit <= gateSpeedStart) gateSpeedLimit = Mathf.Max(13f, gateSpeedStart + 0.5f);
            if (gateSpeedRampPercent <= 0f) gateSpeedRampPercent = 1.1f;
            gateSpeedRampPercent = Mathf.Min(gateSpeedRampPercent, 50f);
            if (gateThickness < 0.02f) gateThickness = 0.14f;
            if (gateHeight < 0.2f) gateHeight = 0.78f;
            if (gateDepth < 0.05f) gateDepth = 0.86f;
            if (gateTravelHalf < playHalfWidth) gateTravelHalf = 12f;
            if (gateVisibleHalf < 1f) gateVisibleHalf = 7.5f;
            float minVisible = playHalfWidth * cellSize + 1.25f;
            if (gateVisibleHalf < minVisible) gateVisibleHalf = minVisible;
            if (gateVisibleHalf > gateTravelHalf - 1f) gateVisibleHalf = Mathf.Max(minVisible, gateTravelHalf - 1f);
            gateSpeedJitterPercent = Mathf.Clamp(gateSpeedJitterPercent, 0f, 50f);
            if (gateGapStart <= 0f) gateGapStart = 37f;
            if (gateGapMinSeconds < 0.01f) gateGapMinSeconds = 0.185f;
            gateGapJitterStartPercent = Mathf.Clamp(gateGapJitterStartPercent, 0f, 100f);
            gateGapJitterEndPercent = Mathf.Clamp(gateGapJitterEndPercent, 0f, 100f);
            if (safeStartRows < 1) safeStartRows = 5;
            if (aheadRows < 4) aheadRows = 16;
            if (behindRows < 1) behindRows = 7;
            if (maxConsecutiveGateLanes < 1) maxConsecutiveGateLanes = 2;
            if (photonRowChance < 0f) photonRowChance = 0.14f;
            if (photonLateralChance < 0f) photonLateralChance = 0f;
            if (photonLateralReach < 1) photonLateralReach = 1;
            if (photonPickupRadius < 0.05f) photonPickupRadius = 0.45f;
            if (betaPerPhoton <= 0f) betaPerPhoton = 0.16f;
            if (highScoreMinScale <= 0f) highScoreMinScale = 20f;
            if (scorePerDistance <= 0f) scorePerDistance = 1f;
            if (portraitFov < 10f) portraitFov = 48f;
            if (landscapeFov < 10f) landscapeFov = 42f;
            if (portraitSide < 0.2f) portraitSide = 2.5f;
            if (landscapeSide < 0.2f) landscapeSide = 3.3f;
            if (cameraPitch < 5f || cameraPitch > 85f) cameraPitch = 50f;
            if (portraitAspect < 0.2f) portraitAspect = 0.5625f;
            if (landscapeAspect <= portraitAspect) landscapeAspect = 1.7778f;
            if (cameraSmoothTime < 0.01f) cameraSmoothTime = 0.14f;
            if (swipeThresholdPixels < 8f) swipeThresholdPixels = 36f;
        }
    }
}
