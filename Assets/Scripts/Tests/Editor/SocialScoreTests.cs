using NUnit.Framework;
using UnityEngine;

namespace Tests.Editor
{
    public class SocialScoreTests
    {
        /// <summary>
        /// Replicates the cooperation score formula from SocialRelationshipConsideration.
        /// normOpinion * opinionWeight + normFamiliarity * (1 - opinionWeight)
        /// </summary>
        private static float CalculateCooperationScore(float opinion, float familiarity, float opinionWeight = 0.6f)
        {
            float normOpinion = Mathf.Clamp01((opinion + 100f) / 200f);
            float normFamiliarity = Mathf.Clamp01(familiarity / 100f);
            return normOpinion * opinionWeight + normFamiliarity * (1f - opinionWeight);
        }

        /// <summary>
        /// Replicates the conflict score formula.
        /// (1 - normOpinion) * opinionWeight + normFamiliarity * (1 - opinionWeight)
        /// </summary>
        private static float CalculateConflictScore(float opinion, float familiarity, float opinionWeight = 0.6f)
        {
            float normOpinion = Mathf.Clamp01((opinion + 100f) / 200f);
            float normFamiliarity = Mathf.Clamp01(familiarity / 100f);
            float dislike = 1f - normOpinion;
            return dislike * opinionWeight + normFamiliarity * (1f - opinionWeight);
        }

        [Test]
        public void Cooperation_NeutralOpinion_MidScore()
        {
            float score = CalculateCooperationScore(0f, 50f);
            Assert.AreEqual(0.5f, score, 0.001f);
        }

        [Test]
        public void Cooperation_MaxLikeAndFamiliarity_ReturnsOne()
        {
            float score = CalculateCooperationScore(100f, 100f);
            Assert.AreEqual(1.0f, score, 0.001f);
        }

        [Test]
        public void Cooperation_MaxDislike_LowScore()
        {
            float score = CalculateCooperationScore(-100f, 0f);
            Assert.AreEqual(0f, score, 0.001f);
        }

        [Test]
        public void Conflict_HighDislike_HighScore()
        {
            float score = CalculateConflictScore(-100f, 100f);
            Assert.AreEqual(1.0f, score, 0.001f);
        }

        [Test]
        public void Conflict_MaxLike_LowScore()
        {
            float score = CalculateConflictScore(100f, 0f);
            Assert.AreEqual(0f, score, 0.001f);
        }

        [Test]
        public void Conflict_NeutralOpinion_MidScore()
        {
            float score = CalculateConflictScore(0f, 50f);
            Assert.AreEqual(0.5f, score, 0.001f);
        }

        [Test]
        public void OpinionNormalisation_ClampsExtremes()
        {
            float normLow = Mathf.Clamp01((-200f + 100f) / 200f);
            Assert.AreEqual(0f, normLow, 0.001f);

            float normHigh = Mathf.Clamp01((200f + 100f) / 200f);
            Assert.AreEqual(1f, normHigh, 0.001f);
        }
    }
}