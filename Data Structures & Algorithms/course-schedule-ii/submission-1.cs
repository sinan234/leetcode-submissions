public class Solution {
    public int[] FindOrder(int numCourses, int[][] prerequisites) {
        int[] state = new int[numCourses];
        List<int> res = new List<int>();

        Dictionary<int,List<int>> d = new Dictionary<int,List<int>>();
        Queue<int> q = new Queue<int>();

        foreach(var item in prerequisites){
            state[item[0]] ++;

            if(!d.TryGetValue( item[1], out List<int> courses))
            {
                courses = new List<int>();
                d[item[1]] = courses;
            }   
            courses.Add(item[0]);
        }

        foreach(var item in state){
            Console.Write($"State is {item}");
        }

        for(int i=0;i<numCourses;i++)
        {
            if(state[i] ==0){
                q.Enqueue(i);
            }
        }

        while(q.Count > 0){
            int item = q.Dequeue();

            res.Add(item);

            if(d.TryGetValue( item, out List<int> courses))
            {
                foreach(int i in courses){
                    state[i] --;

                    if(state[i] ==0){
                        q.Enqueue(i);
                    }
                }
            }
        }

if (res.Count != numCourses) {
    return Array.Empty<int>();
}
return res.ToArray();
    }
}
