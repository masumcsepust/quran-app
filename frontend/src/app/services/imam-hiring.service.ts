import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface ReactionCounts { [type: string]: number | undefined }

export interface PostSummary {
  id: number;
  title: string;
  mosqueName: string;
  city: string;
  country: string;
  salaryRange: string | null;
  postedAt: string;
  reactionCounts: ReactionCounts;
  averageRating: number;
  reviewCount: number;
  commentCount: number;
}

export interface PostDetail extends PostSummary {
  description: string;
  requirements: string;
  contactEmail: string;
}

export interface CreatePostRequest {
  title: string; mosqueName: string; city: string; country: string;
  description: string; requirements: string;
  salaryRange: string | null; contactEmail: string;
}

export interface ApplyRequest {
  applicantName: string; applicantEmail: string;
  phone: string | null; coverLetter: string;
}

export interface ApplyResponse { applicationId: number; message: string; }

export interface CommentItem {
  id: number; authorName: string; content: string; createdAt: string;
}

export interface ReactionsResponse {
  counts: ReactionCounts;
  myReactions: string[];
}

export interface ReviewItem {
  id: number; reviewerName: string;
  rating: number; reviewText: string; createdAt: string;
}

export interface ReviewsResponse {
  averageRating: number; totalCount: number; items: ReviewItem[];
}

@Injectable({ providedIn: 'root' })
export class ImamHiringService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1/imam-hiring';

  // Posts
  getPosts(): Observable<PostSummary[]> { return this.http.get<PostSummary[]>(`${this.base}/posts`); }
  getPost(id: number): Observable<PostDetail> { return this.http.get<PostDetail>(`${this.base}/posts/${id}`); }
  createPost(req: CreatePostRequest): Observable<PostDetail> { return this.http.post<PostDetail>(`${this.base}/posts`, req); }
  updatePost(id: number, req: CreatePostRequest): Observable<PostDetail> { return this.http.put<PostDetail>(`${this.base}/posts/${id}`, req); }
  deletePost(id: number): Observable<void> { return this.http.delete<void>(`${this.base}/posts/${id}`); }
  apply(postId: number, req: ApplyRequest): Observable<ApplyResponse> { return this.http.post<ApplyResponse>(`${this.base}/posts/${postId}/apply`, req); }

  // Comments
  getComments(postId: number): Observable<CommentItem[]> { return this.http.get<CommentItem[]>(`${this.base}/posts/${postId}/comments`); }
  addComment(postId: number, req: { authorName: string; authorEmail?: string; content: string }): Observable<CommentItem> {
    return this.http.post<CommentItem>(`${this.base}/posts/${postId}/comments`, req);
  }
  deleteComment(commentId: number): Observable<void> { return this.http.delete<void>(`${this.base}/comments/${commentId}`); }

  // Reactions
  getReactions(postId: number, clientId: string): Observable<ReactionsResponse> {
    return this.http.get<ReactionsResponse>(`${this.base}/posts/${postId}/reactions?clientId=${clientId}`);
  }
  toggleReaction(postId: number, clientId: string, type: string): Observable<ReactionsResponse> {
    return this.http.post<ReactionsResponse>(`${this.base}/posts/${postId}/reactions`, { clientId, type });
  }

  // Reviews
  getReviews(postId: number): Observable<ReviewsResponse> { return this.http.get<ReviewsResponse>(`${this.base}/posts/${postId}/reviews`); }
  addReview(postId: number, req: { reviewerName: string; rating: number; reviewText: string }): Observable<ReviewItem> {
    return this.http.post<ReviewItem>(`${this.base}/posts/${postId}/reviews`, req);
  }
}
