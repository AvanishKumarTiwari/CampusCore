# =========================================
# VPC
# =========================================

resource "aws_vpc" "main_vpc" {
  cidr_block           = "10.0.0.0/16"
  enable_dns_support   = true
  enable_dns_hostnames = true

  tags = {
    Name = "MVC-VPC"
  }
}

# =========================================
# INTERNET GATEWAY
# =========================================

resource "aws_internet_gateway" "igw" {
  vpc_id = aws_vpc.main_vpc.id

  tags = {
    Name = "MVC-IGW"
  }
}

# =========================================
# PUBLIC SUBNET 1
# =========================================

resource "aws_subnet" "public_subnet_1" {
  vpc_id                  = aws_vpc.main_vpc.id
  cidr_block              = "10.0.1.0/24"
  availability_zone       = "ap-south-1a"
  map_public_ip_on_launch = true

  tags = {
    Name = "Public-Subnet-1"
  }
}

# =========================================
# PUBLIC SUBNET 2
# =========================================

resource "aws_subnet" "public_subnet_2" {
  vpc_id                  = aws_vpc.main_vpc.id
  cidr_block              = "10.0.2.0/24"
  availability_zone       = "ap-south-1b"
  map_public_ip_on_launch = true

  tags = {
    Name = "Public-Subnet-2"
  }
}

# =========================================
# ROUTE TABLE
# =========================================

resource "aws_route_table" "public_rt" {
  vpc_id = aws_vpc.main_vpc.id

  route {
    cidr_block = "0.0.0.0/0"
    gateway_id = aws_internet_gateway.igw.id
  }

  tags = {
    Name = "Public-RT"
  }
}

# =========================================
# ROUTE TABLE ASSOCIATION
# =========================================

resource "aws_route_table_association" "rta1" {
  subnet_id      = aws_subnet.public_subnet_1.id
  route_table_id = aws_route_table.public_rt.id
}

resource "aws_route_table_association" "rta2" {
  subnet_id      = aws_subnet.public_subnet_2.id
  route_table_id = aws_route_table.public_rt.id
}

# =========================================
# SECURITY GROUP
# =========================================

resource "aws_security_group" "mvc_sg" {
  name        = "mvc-security-group"
  description = "Allow HTTP HTTPS SSH"
  vpc_id      = aws_vpc.main_vpc.id

  ingress {
    description = "HTTP"
    from_port   = 80
    to_port     = 80
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
  }

  ingress {
    description = "HTTPS"
    from_port   = 443
    to_port     = 443
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
  }

  ingress {
    description = "SSH"
    from_port   = 22
    to_port     = 22
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
  }

  ingress {
    description = "Application Port"
    from_port   = 5000
    to_port     = 5000
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
  }

  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
  }

  tags = {
    Name = "MVC-SG"
  }
}

# =========================================
# EC2 INSTANCE 1
# =========================================

resource "aws_instance" "mvc_server_1" {
  ami                    = "ami-07a00cf47dbbc844c"
  instance_type          = "t3.micro"
  subnet_id              = aws_subnet.public_subnet_1.id
  vpc_security_group_ids = [aws_security_group.mvc_sg.id]
  key_name               = var.key_name

  tags = {
    Name = "MVC-Server-1"
  }
}

# =========================================
# EC2 INSTANCE 2
# =========================================

resource "aws_instance" "mvc_server_2" {
  ami                    = "ami-07a00cf47dbbc844c"
  instance_type          = "t3.micro"
  subnet_id              = aws_subnet.public_subnet_2.id
  vpc_security_group_ids = [aws_security_group.mvc_sg.id]
  key_name               = var.key_name

  tags = {
    Name = "MVC-Server-2"
  }
}

# =========================================
# TARGET GROUP
# =========================================

resource "aws_lb_target_group" "mvc_tg" {
  name     = "mvc-target-group"
  port     = 5000
  protocol = "HTTP"
  vpc_id   = aws_vpc.main_vpc.id

  health_check {
    path                = "/"
    protocol            = "HTTP"
    matcher             = "200"
    interval            = 30
    timeout             = 5
    healthy_threshold   = 2
    unhealthy_threshold = 2
  }

  tags = {
    Name = "MVC-TG"
  }
}

# =========================================
# TARGET GROUP ATTACHMENT
# =========================================

resource "aws_lb_target_group_attachment" "tg_attach_1" {
  target_group_arn = aws_lb_target_group.mvc_tg.arn
  target_id        = aws_instance.mvc_server_1.id
  port             = 5000
}

resource "aws_lb_target_group_attachment" "tg_attach_2" {
  target_group_arn = aws_lb_target_group.mvc_tg.arn
  target_id        = aws_instance.mvc_server_2.id
  port             = 5000
}

# =========================================
# APPLICATION LOAD BALANCER
# =========================================

resource "aws_lb" "mvc_alb" {
  name               = "mvc-load-balancer"
  internal           = false
  load_balancer_type = "application"
  security_groups    = [aws_security_group.mvc_sg.id]

  subnets = [
    aws_subnet.public_subnet_1.id,
    aws_subnet.public_subnet_2.id
  ]

  tags = {
    Name = "MVC-ALB"
  }
}

# =========================================
# LOAD BALANCER LISTENER
# =========================================

resource "aws_lb_listener" "http_listener" {
  load_balancer_arn = aws_lb.mvc_alb.arn
  port              = 80
  protocol          = "HTTP"

  default_action {
    type             = "forward"
    target_group_arn = aws_lb_target_group.mvc_tg.arn
  }
}