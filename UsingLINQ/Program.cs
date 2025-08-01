using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingLINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Post> posts = PostRepository.GetSamplePosts();
            // count the posts
            Console.WriteLine($"\nTotal posts: {posts.Count}");
            // most liked post
            var topPost = posts.OrderByDescending(post => post.Likes).ToList()[0];
            Console.WriteLine($"\nMost Liked Post: {topPost.Content} - {topPost.Likes} Likes");
            // all posts containing morning
            Console.WriteLine("\nPosts mentioning 'morning':");
            foreach (var post in posts.Where(p => p.Content.ToLower().Contains("morning")))
            {
                Console.WriteLine($"ID: {post.Id}; Message: {post.Content}; Likes: {post.Likes}");
            }
            // average post likes
            var likeAvg = posts.Average(p => p.Likes);
            Console.WriteLine($"\nAverage likes per post: {likeAvg}");
            // top 3 posts
            var top3 = posts.OrderByDescending(p => p.Likes).Take(3);
            Console.WriteLine("\nTop 3 Posts:");
            foreach (var post in top3)
            {
                Console.WriteLine($"ID: {post.Id}; Message: {post.Content}; Likes: {post.Likes}");
            }
        }
    }
}
//////////////////////////////////////////// END OF FILE \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
