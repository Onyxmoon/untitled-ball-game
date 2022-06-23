using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
[Serializable]
public class GenerationData
    {
        public GameObject Player;
        public GameObject StartingPlatform;
        public GameObject EndingPlatform;
        [SerializeField]
        private List<GameObject> generationPlatforms;
        [Range(0.1f, 42)]
        public float MinimumJumpDistance = 0.1f;
        [Range(0.1f, 42)]
        public float MaximumJumpDistance = 0.1f;
        public float clearanceSize = 20.0f;
        [Range(5, 250)]
        public int PlatformAmount;
        public int GenerationSeed;
        
        private int _clearanceMultiplier = 5;
        public int clearanceMultiplier()
        {
            return _clearanceMultiplier;
        }
        public List<GameObject> GetGenerationPlatforms()
        {
            return generationPlatforms;
        }
        public GenerationData Clone()
        {
            GenerationData dataClone = new GenerationData();
            dataClone.Player = this.Player;
            dataClone.StartingPlatform = this.StartingPlatform;
            dataClone.EndingPlatform = this.EndingPlatform;
            dataClone.generationPlatforms = new List<GameObject>();
            dataClone.generationPlatforms.InsertRange(0, this.generationPlatforms);
            dataClone.MinimumJumpDistance = this.MinimumJumpDistance;
            dataClone.MaximumJumpDistance = this.MaximumJumpDistance;
            dataClone.clearanceSize = this.clearanceSize;
            dataClone._clearanceMultiplier = this._clearanceMultiplier;
            dataClone.PlatformAmount = this.PlatformAmount;
            dataClone.GenerationSeed = this.GenerationSeed;
            return dataClone;
        }
        public bool HasNullRef()
        {
            bool hasNull = false;
            if(this.Player == null)
            {
                hasNull = true;
            }
            if(this.StartingPlatform == null)
            {
                hasNull = true;
            }
            if(this.EndingPlatform == null)
            {
                hasNull = true;
            }
            if(this.GetGenerationPlatforms() == null)
            {
                hasNull = true;
            } else
            {
                bool IsFilled = true;
                if(this.GetGenerationPlatforms().Count > 0)
                {
                    IsFilled = false;
                    for(int i = 0; i < this.GetGenerationPlatforms().Count; i++)
                    {
                        if (this.GetGenerationPlatforms()[i]== null)
                        {
                            IsFilled = true;
                        }
                    }
                }
                if(IsFilled)
                {
                    hasNull = true;
                }
            }
            return hasNull;
        }
        public bool IsEqualTo(GenerationData other)
        {
            bool isEqual = true;
            if(this.Player != other.Player)
            {
                isEqual = false;
            }
            if(this.StartingPlatform != other.StartingPlatform)
            {
                isEqual = false;
            }
            if(this.EndingPlatform != other.EndingPlatform)
            {
                isEqual = false;
            }
            if(this.GetGenerationPlatforms().Count != other.GetGenerationPlatforms().Count)
            {
                isEqual = false;
            }
            if(this.GetGenerationPlatforms().Count == other.GetGenerationPlatforms().Count)
            {
                List<GameObject> currentGeneration = this.GetGenerationPlatforms();
                List<GameObject> lastGeneration = other.GetGenerationPlatforms();
                for(int i = 0; i <currentGeneration.Count; i++)
                {
                    if(currentGeneration[i] != lastGeneration[i])
                    {
                        isEqual = false;
                    }
                }
            }
            if(this.MinimumJumpDistance != other.MinimumJumpDistance)
            {
                isEqual = false;
            }
            if(this.MaximumJumpDistance != other.MaximumJumpDistance)
            {
                if(this.MaximumJumpDistance != other.MinimumJumpDistance)
                {
                    isEqual = false;
                }
            }
            if(this.clearanceSize != other.clearanceSize)
            {
                if(this.clearanceSize != other.MaximumJumpDistance * _clearanceMultiplier)
                {
                    isEqual = false;
                }
            }
            if(this.PlatformAmount != other.PlatformAmount)
            {
                isEqual = false;
            }
            if (this.GenerationSeed != other.GenerationSeed)
            {
                isEqual = false;
            }
            return isEqual;
        }
    }