import { Component, inject, signal, computed, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  ImamHiringService, PostSummary, PostDetail,
  CreatePostRequest, ApplyRequest,
  CommentItem, ReviewsResponse, ReactionsResponse
} from '../services/imam-hiring.service';
import { AuthService } from '../services/auth.service';

type View = 'list' | 'detail' | 'create' | 'apply';

const REACTION_META: Record<string, { emoji: string; label: string }> = {
  Like:       { emoji: '👍', label: 'Like' },
  Love:       { emoji: '❤️', label: 'Love' },
  Pray:       { emoji: '🤲', label: 'Pray' },
  MashaAllah: { emoji: '✨', label: "Masha'Allah" },
};

@Component({
  selector: 'app-imam-hiring',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './imam-hiring.component.html',
  styleUrl: './imam-hiring.component.scss'
})
export class ImamHiringComponent implements OnInit {
  private readonly svc = inject(ImamHiringService);
  readonly auth = inject(AuthService);
  isLoggedIn = computed(() => !!this.auth.currentUser());

  readonly reactionKeys = Object.keys(REACTION_META);
  readonly reactionMeta = REACTION_META;

  // ── routing state ────────────────────────────────────────────────────
  view = signal<View>('list');
  posts = signal<PostSummary[]>([]);
  selectedPost = signal<PostDetail | null>(null);
  isLoading = signal(false);
  successMsg = signal('');
  errorMsg = signal('');

  // ── detail: tabs ─────────────────────────────────────────────────────
  activeTab = signal<'about' | 'reviews' | 'comments'>('about');

  // ── detail: reactions ────────────────────────────────────────────────
  reactions = signal<ReactionsResponse>({ counts: {}, myReactions: [] });

  // ── detail: comments ─────────────────────────────────────────────────
  comments = signal<CommentItem[]>([]);
  commentForm = { authorName: '', authorEmail: '', content: '' };
  isSubmittingComment = signal(false);

  // ── detail: reviews ──────────────────────────────────────────────────
  reviewsData = signal<ReviewsResponse>({ averageRating: 0, totalCount: 0, items: [] });
  reviewForm = { reviewerName: '', rating: 0, reviewText: '' };
  hoverRating = signal(0);
  isSubmittingReview = signal(false);

  // ── apply form ───────────────────────────────────────────────────────
  applyForm: ApplyRequest = { applicantName: '', applicantEmail: '', phone: null, coverLetter: '' };
  applyPostId = signal<number | null>(null);

  // ── create form ──────────────────────────────────────────────────────
  form: CreatePostRequest = {
    title: '', mosqueName: '', city: '', country: '',
    description: '', requirements: '', salaryRange: null, contactEmail: ''
  };

  // ── client identity (persisted in localStorage for reactions) ─────────
  private readonly clientId: string = (() => {
    const key = 'ih_client_id';
    let id = localStorage.getItem(key);
    if (!id) { id = crypto.randomUUID(); localStorage.setItem(key, id); }
    return id;
  })();

  ngOnInit() { this.loadPosts(); }

  // ── posts ─────────────────────────────────────────────────────────────
  loadPosts() {
    this.isLoading.set(true);
    this.svc.getPosts().subscribe({
      next: posts => { this.posts.set(posts); this.isLoading.set(false); },
      error: () => { this.isLoading.set(false); this.errorMsg.set('Failed to load posts.'); }
    });
  }

  openDetail(id: number) {
    this.isLoading.set(true);
    this.activeTab.set('about');
    this.svc.getPost(id).subscribe({
      next: post => {
        this.selectedPost.set(post);
        this.view.set('detail');
        this.isLoading.set(false);
        this.loadDetailData(id);
      },
      error: () => { this.isLoading.set(false); }
    });
  }

  private loadDetailData(postId: number) {
    this.svc.getReactions(postId, this.clientId).subscribe(r => this.reactions.set(r));
    this.svc.getComments(postId).subscribe(c => this.comments.set(c));
    this.svc.getReviews(postId).subscribe(r => this.reviewsData.set(r));
  }

  // ── reactions ─────────────────────────────────────────────────────────
  toggleReaction(type: string) {
    const post = this.selectedPost();
    if (!post) return;
    this.svc.toggleReaction(post.id, this.clientId, type).subscribe(r => this.reactions.set(r));
  }

  hasReacted(type: string) { return this.reactions().myReactions.includes(type); }
  reactionCount(type: string) { return this.reactions().counts[type] ?? 0; }

  totalReactions = computed(() =>
    Object.values(this.reactions().counts).reduce((s: number, c) => s + (c ?? 0), 0));

  // ── comments ──────────────────────────────────────────────────────────
  submitComment() {
    const post = this.selectedPost();
    if (!post || !this.commentForm.content.trim() || !this.commentForm.authorName.trim()) return;
    this.isSubmittingComment.set(true);
    this.svc.addComment(post.id, {
      authorName: this.commentForm.authorName,
      authorEmail: this.commentForm.authorEmail || undefined,
      content: this.commentForm.content
    }).subscribe({
      next: c => {
        this.comments.update(list => [...list, c]);
        this.commentForm = { authorName: '', authorEmail: '', content: '' };
        this.isSubmittingComment.set(false);
      },
      error: () => this.isSubmittingComment.set(false)
    });
  }

  deleteComment(commentId: number) {
    this.svc.deleteComment(commentId).subscribe(() =>
      this.comments.update(list => list.filter(c => c.id !== commentId)));
  }

  // ── reviews ───────────────────────────────────────────────────────────
  setRating(r: number) { this.reviewForm.rating = r; }
  setHover(r: number) { this.hoverRating.set(r); }
  clearHover() { this.hoverRating.set(0); }
  starFilled(star: number) { return star <= (this.hoverRating() || this.reviewForm.rating); }

  submitReview() {
    const post = this.selectedPost();
    if (!post || !this.reviewForm.reviewerName.trim() || !this.reviewForm.rating) return;
    this.isSubmittingReview.set(true);
    this.svc.addReview(post.id, this.reviewForm).subscribe({
      next: r => {
        this.reviewsData.update(d => ({
          averageRating: parseFloat(((d.averageRating * d.totalCount + r.rating) / (d.totalCount + 1)).toFixed(1)),
          totalCount: d.totalCount + 1,
          items: [r, ...d.items]
        }));
        this.reviewForm = { reviewerName: '', rating: 0, reviewText: '' };
        this.isSubmittingReview.set(false);
      },
      error: () => this.isSubmittingReview.set(false)
    });
  }

  stars = [1, 2, 3, 4, 5];

  // ── application ───────────────────────────────────────────────────────
  openApply(post: PostDetail) {
    this.applyPostId.set(post.id);
    this.applyForm = { applicantName: '', applicantEmail: '', phone: null, coverLetter: '' };
    this.view.set('apply');
  }

  submitApplication() {
    const postId = this.applyPostId();
    if (!postId) return;
    this.isLoading.set(true);
    this.errorMsg.set('');
    this.svc.apply(postId, this.applyForm).subscribe({
      next: res => {
        this.successMsg.set(res.message);
        this.isLoading.set(false);
        this.view.set('list');
      },
      error: () => { this.errorMsg.set('Failed to submit. Please try again.'); this.isLoading.set(false); }
    });
  }

  // ── create post ───────────────────────────────────────────────────────
  openCreate() {
    this.form = {
      title: '', mosqueName: '', city: '', country: '',
      description: '', requirements: '', salaryRange: null, contactEmail: ''
    };
    this.view.set('create');
  }

  submitPost() {
    this.isLoading.set(true);
    this.errorMsg.set('');
    this.svc.createPost(this.form).subscribe({
      next: () => {
        this.successMsg.set('Position published!');
        this.isLoading.set(false);
        this.loadPosts();
        this.view.set('list');
      },
      error: () => { this.errorMsg.set('Failed to create post.'); this.isLoading.set(false); }
    });
  }

  deletePost(id: number) {
    if (!confirm('Delete this job post?')) return;
    this.svc.deletePost(id).subscribe({
      next: () => {
        this.posts.update(ps => ps.filter(p => p.id !== id));
        if (this.view() === 'detail') this.goList();
      }
    });
  }

  // ── helpers ───────────────────────────────────────────────────────────
  goList() { this.view.set('list'); this.selectedPost.set(null); this.clearAlerts(); }
  clearAlerts() { this.successMsg.set(''); this.errorMsg.set(''); }

  formatDate(d: string) {
    return new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
  }

  formatTime(d: string) {
    return new Date(d).toLocaleString('en-GB', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' });
  }

  ratingLabel(r: number) {
    return ['', 'Poor', 'Fair', 'Good', 'Great', 'Excellent'][r] ?? '';
  }

  avatarLetter(name: string) { return name.charAt(0).toUpperCase(); }

  ratingPercent = computed(() => {
    const avg = this.reviewsData().averageRating;
    return (avg / 5) * 100;
  });
}
