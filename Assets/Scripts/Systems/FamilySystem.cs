using System.Collections.Generic;
using JourneyToTheWest.Data;

namespace JourneyToTheWest.Systems
{
    public class FamilySystem
    {
        private readonly List<FamilyMemberState> members = new List<FamilyMemberState>();

        public FamilySystem()
        {
            ResetMembers(CreateDefaultMembers());
        }

        public IReadOnlyList<FamilyMemberState> Members => members;

        public void ResetMembers(IEnumerable<FamilyMemberState> sourceMembers)
        {
            members.Clear();
            if (sourceMembers == null)
            {
                return;
            }

            foreach (var member in sourceMembers)
            {
                if (member == null)
                {
                    continue;
                }

                members.Add(CloneMember(member));
            }
        }

        public List<FamilyMemberState> CreateDefaultMembers()
        {
            return new List<FamilyMemberState>
            {
                new FamilyMemberState { Name = "阿春", StatusNote = "正在整理车内物资。" },
                new FamilyMemberState { Name = "小满", StatusNote = "一路上总想看看车外。" },
                new FamilyMemberState { Name = "陈叔", StatusNote = "关心牛车与道路情况。" }
            };
        }

        public void UpdateFamilyStates(ResourceState resources)
        {
            foreach (var member in members)
            {
                member.Health = resources.Health;
                member.Mood = resources.Mood;
                member.Fatigue = resources.Fatigue;
                member.HasEvent = resources.Mood <= 4 || resources.Health <= 4 || resources.Fatigue >= 7 || resources.Favor <= 30;
                member.StatusNote = BuildStatusNote(resources);
            }
        }

        public string GetHighestPriorityAlert(ResourceState resources)
        {
            if (resources.Health <= 3)
            {
                return "有人身体状况很差，今晚需要优先休整。";
            }

            if (resources.Flour <= 2)
            {
                return "面粉已经见底，后续几天会非常危险。";
            }

            if (resources.Fuel <= 1)
            {
                return "燃料快见底了，今晚取暖和做饭都会更难。";
            }

            if (resources.Fatigue >= 7)
            {
                return "全家都很疲惫，再硬撑下去容易出事。";
            }

            if (resources.Favor <= 25)
            {
                return "车队里的人情正在变差，后面互助会越来越难。";
            }

            if (resources.Mood <= 3)
            {
                return "家人情绪低落，最好安排更舒适的夜晚。";
            }

            return "一切平稳。";
        }

        private static string BuildStatusNote(ResourceState resources)
        {
            if (resources.Health <= 4)
            {
                return "气色很差，需要尽快休整和照料。";
            }

            if (resources.Fatigue >= 7)
            {
                return "一路上太疲惫了，今晚最好别再硬撑。";
            }

            if (resources.Mood <= 4)
            {
                return "神情有些低落，像是在强打精神。";
            }

            if (resources.Favor <= 30)
            {
                return "对车队近况有些不安，希望你处理好人情往来。";
            }

            return "状态尚可，愿意继续赶路。";
        }

        private static FamilyMemberState CloneMember(FamilyMemberState member)
        {
            return new FamilyMemberState
            {
                Name = member.Name,
                Health = member.Health,
                Mood = member.Mood,
                Fatigue = member.Fatigue,
                HasEvent = member.HasEvent,
                StatusNote = member.StatusNote
            };
        }
    }
}
