// Table of contents
/**** Common ****/
/**** Function to fetch blogs from JSON file ****/
/**** Function to render blogs for a specific page ****/
/**** Function to render pagination buttons ****/
/**** Initial fetch of blogs ****/
/**** Filter blog by category ****/
/**** Blog Detail ****/

//فارسی سازی اعداد و قیمت ها
function toPersianNumber(num) {
    return num.toString().replace(/\d/g, d => '۰۱۲۳۴۵۶۷۸۹'[d]);
  }
  
  function formatPrice(price) {
    return toPersianNumber(price.toLocaleString('en-US')) + ' تومان';
  }
  
//فارسی سازی تاریخ
function convertToJalali(isoDateStr) {
    const gDate = new Date(isoDateStr);
    const gy = gDate.getFullYear();
    const gm = gDate.getMonth() + 1;
    const gd = gDate.getDate();
  
    // الگوریتم تبدیل میلادی به شمسی
    const g_d_m = [0, 31, (gy % 4 === 0 && gy % 100 !== 0 || gy % 400 === 0) ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
    let jy = (gy <= 1600) ? 0 : 979;
    let gy2 = (gy <= 1600) ? gy - 621 : gy - 1600;
    let days = (365 * gy2) + Math.floor((gy2 + 3) / 4) - Math.floor((gy2 + 99) / 100) + Math.floor((gy2 + 399) / 400);
    for (let i = 0; i < gm; ++i) days += g_d_m[i];
    days += gd - 1;
    let j_day_no = days - 79;
    let j_np = Math.floor(j_day_no / 12053);
    j_day_no %= 12053;
    jy += 33 * j_np + 4 * Math.floor(j_day_no / 1461);
    j_day_no %= 1461;
    if (j_day_no >= 366) {
      jy += Math.floor((j_day_no - 1) / 365);
      j_day_no = (j_day_no - 1) % 365;
    }
    const jm_list = [31, 31, 31, 31, 31, 31, 30, 30, 30, 30, 30, 29];
    let jm = 0;
    while (jm < 12 && j_day_no >= jm_list[jm]) {
      j_day_no -= jm_list[jm];
      jm++;
    }
    const jd = j_day_no + 1;
  
    return `${toPersianNumber(jy)}/${toPersianNumber(jm + 1)}/${toPersianNumber(jd)}`;
  }


// Common
const blogContainer = document.querySelector('.blog');
const blogList = document.querySelector('.list-blog');
const listPagination = document.querySelector('.list-pagination');

let currentPage = 1;
const blogsPerPage = blogList ? Number(blogList.getAttribute('data-item')) : 3;
let blogsData = [];

// Function to fetch blogs from JSON file
function fetchBlogs() {
    fetch('./assets/data/Blog.json')
        .then(response => response.json())
        .then(data => {
            blogsData = data;
            renderBlogs(currentPage, blogsData);
            renderPagination(blogsData);
        })
        .catch(error => console.error('Error fetching blogs:', error));
}

// Function to render blogs for a specific page
function renderBlogs(page, blogs = []) {
    blogList.innerHTML = '';
    const blogsToDisplay = blogs.length ? blogs : blogsData;

    const startIndex = (page - 1) * blogsPerPage;
    const endIndex = startIndex + blogsPerPage;
    const displayedBlogs = blogsToDisplay.slice(startIndex, endIndex);

    displayedBlogs.forEach(blog => {
        const blogItem = document.createElement('div');

        if (blogContainer.classList.contains('default')) {
            blogItem.innerHTML = `
                <div class="blog-item style-default h-full cursor-pointer" data-item="${blog.id}">
                    <div class="blog-main h-full block pb-8 border-b border-line">
                        <div class="blog-thumb rounded-[20px] overflow-hidden">
                            <img
                                src=${blog.thumbImg}
                                alt='blog-img'
                                class='w-full duration-500'
                            />
                        </div>
                        <div class="blog-infor mt-7">
                            <div class="blog-tag bg-green py-1 px-2.5 rounded-full text-button-uppercase inline-block">${blog.tag}</div>
                            <div class="heading6 blog-title mt-3 duration-300">${blog.title}</div>
                            <div class="flex items-center gap-2 mt-2">
                                <div class="blog-author caption1 text-secondary">توسط ${blog.author}</div>
                                <span class='w-[20px] h-[1px] bg-black'></span>
                                <div class="blog-date caption1 text-secondary">${convertToJalali(blog.date)}</div>
                            </div>
                            <div class="body1 text-secondary mt-4">${blog.shortDesc}</div>
                            <div class="text-button underline mt-4">بیشتر بخوانید</div>
                        </div>
                    </div>
                </div>
            `
            blogList.appendChild(blogItem);
        }
        else if (blogContainer.classList.contains('list')) {
            blogItem.innerHTML = `
                <div class="blog-item style-list h-full cursor-pointer" data-item="${blog.id}">
                    <div class="blog-main h-full flex items-center max-md:flex-col md:items-center gap-8 gap-y-5">
                        <div class="blog-thumb md:w-1/2 w-full rounded-[20px] overflow-hidden flex-shrink-0">
                            <img
                                src=${blog.thumbImg}
                                alt='blog-img'
                                class='w-full duration-500 flex-shrink-0'
                            />
                        </div>
                        <div class="blog-infor">
                            <div class="blog-tag bg-green py-1 px-2.5 rounded-full text-button-uppercase inline-block">${blog.tag}</div>
                            <div class="heading6 blog-title mt-3 duration-300">${blog.title}</div>
                            <div class="flex items-center gap-2 mt-2">
                                <div class="blog-author caption1 text-secondary">توسط ${blog.author}</div>
                                <span class='w-[20px] h-[1px] bg-black'></span>
                                <div class="blog-date caption1 text-secondary">${convertToJalali(blog.date)}</div>
                            </div>
                            <div class="body1 text-secondary mt-4">${blog.shortDesc}</div>
                            <div class="text-button underline mt-4">بیشتر بخوانید</div>
                        </div>
                    </div>
                </div>
            `
            blogList.appendChild(blogItem);
        } else {
            blogItem.innerHTML = `
                <div class="blog-item style-one h-full cursor-pointer" data-item="${blog.id}">
                    <div class="blog-main h-full block">
                        <div class="blog-thumb rounded-[20px] overflow-hidden">
                            <img
                                src=${blog.thumbImg}
                                alt='blog-img'
                                class='w-full duration-500'
                            />
                        </div>
                        <div class="blog-infor mt-7">
                            <div class="blog-tag bg-green py-1 px-2.5 rounded-full text-button-uppercase inline-block">${blog.tag}</div>
                            <div class="heading6 blog-title mt-3 duration-300">${blog.title}</div>
                            <div class="flex items-center gap-2 mt-2">
                                <div class="blog-author caption1 text-secondary">توسط ${blog.author}</div>
                                <span class='w-[20px] h-[1px] bg-black'></span>
                                <div class="blog-date caption1 text-secondary">${convertToJalali(blog.date)}</div>
                            </div>
                        </div>
                    </div>
                </div>
            `
            blogList.appendChild(blogItem);
        }

        const blogItems = document.querySelectorAll('.blog-item')

        blogItems.forEach(blog => {
            // redirect to detail
            blog.addEventListener('click', () => {
                const blogId = blog.getAttribute('data-item')
                window.location.href = `blog-detail1.html?id=${blogId}`;
            })
        })
    });
}

// Function to render pagination buttons
function renderPagination(blogs = []) {
    listPagination.innerHTML = '';
    const blogsToDisplay = blogs.length ? blogs : blogsData;

    const totalPages = Math.ceil(blogsToDisplay.length / blogsPerPage);

    for (let i = 1; i <= totalPages; i++) {
        const button = document.createElement('button');
        button.textContent = toPersianNumber(i);

        if (i === 1) {
            button.classList.add('active')
        }

        button.addEventListener('click', () => {
            currentPage = i;
            if (listPagination.querySelector('.active')) {
                listPagination.querySelector('.active').classList.remove('active')
            }
            button.classList.add('active')
            renderBlogs(currentPage);
        });
        listPagination.appendChild(button);
    }
}

// Initial fetch of blogs
if (blogList) {
    fetchBlogs();
}


// Filter blog by category
const listCate = document.querySelector('.filter-category .list-cate')
const cateItems = document.querySelectorAll('.filter-category .list-cate .cate-item')

cateItems.forEach(item => {
    item.addEventListener('click', () => {
        if (listCate.querySelector('.active')) {
            listCate.querySelector('.active').classList.remove('active')
        }
        item.classList.add('active')

        const selectedCate = item.getAttribute('data-item')
        let blogFilter = blogsData.filter(blog =>
            blog.category === selectedCate
        )

        renderBlogs(1, blogFilter)
        renderPagination(blogFilter)
        if (blogFilter.length <= 3) {
            listPagination.remove()
        } else {
            if (listPagination.querySelector('.active')) {
                listPagination.querySelector('.active').classList.remove('active')
            }
            listPagination.querySelector('button').classList.add('active')
        }
    })
})


// Detail
const pathname = new URL(window.location.href)
const blogId = pathname.searchParams.get('id') === null ? '1' : pathname.searchParams.get('id')
const blogDetail = document.querySelector('.blog-detail')


if (blogDetail) {
    fetch('./assets/data/Blog.json')
        .then(response => response.json())
        .then(data => {
            const blogMain = data[Number(blogId) - 1]
    
            blogDetail.querySelector('.blog-img').setAttribute('src', blogMain.coverImg)
            blogDetail.querySelector('.blog-tag').innerHTML = blogMain.tag
            blogDetail.querySelector('.blog-title').innerHTML = blogMain.title
            blogDetail.querySelectorAll('.avatar img').forEach(img => {
                img.setAttribute('src', blogMain.avatar)
            })
            blogDetail.querySelectorAll('.blog-author').forEach(item => {
                item.innerHTML = blogMain.author
            })
            blogDetail.querySelector('.blog-date').innerHTML = convertToJalali(blogMain.date)
            blogDetail.querySelector('.blog-description').innerHTML = blogMain.description
    
            const listImg = blogDetail.querySelector('.list-img')
    
            blogMain.subImg.map(item => {
                const imgItem = document.createElement('div')
                imgItem.innerHTML = `
                    <img src=${item} alt='img' class='w-full rounded-3xl' />
                `
                listImg.appendChild(imgItem)
            })
    
            // Next, prev blog title
            const prevTitle = blogDetail.querySelector('.next-pre .left')
            const nextTitle = blogDetail.querySelector('.next-pre .right')
    
            if (blogId === '1') {
                prevTitle.querySelector('.prev').innerHTML = data[data.length - 1].title
                prevTitle.addEventListener('click', () => {
                    window.location.href = `blog-detail1.html?id=${data[data.length - 1].id}`;
                })
            } else {
                prevTitle.querySelector('.prev').innerHTML = data[Number(blogId) - 2].title
                prevTitle.addEventListener('click', () => {
                    window.location.href = `blog-detail1.html?id=${data[Number(blogId) - 2].id}`;
                })
            }
    
            if (Number(blogId) === data.length) {
                nextTitle.querySelector('.next').innerHTML = data[0].title
                nextTitle.addEventListener('click', () => {
                    window.location.href = `blog-detail1.html?id=1`;
                })
            } else {
                nextTitle.querySelector('.next').innerHTML = data[Number(blogId)].title
                nextTitle.addEventListener('click', () => {
                    window.location.href = `blog-detail1.html?id=${data[Number(blogId)].id}`;
                })
            }
        })
        .catch(error => console.error('Error fetching blogs:', error));
}
