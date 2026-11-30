using System.Collections.Generic;
using UnityEngine;

namespace VastMetaverseTools.Avatars
{
    [CreateAssetMenu(fileName = "Avatar Reference List", menuName = "MetaversePackage/AvatarReferenceList")]
    public class AvatarReferenceList : ScriptableObject
    {
        [SerializeField] private AvatarReference[] _avatarList;

        public List<AvatarReference> AvatarList => new List<AvatarReference>(_avatarList);
    }
}
