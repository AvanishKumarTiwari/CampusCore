output "load_balancer_dns" {
  value = aws_lb.mvc_alb.dns_name
}

output "ec2_public_ip_1" {
  value = aws_instance.mvc_server_1.public_ip
}

output "ec2_public_ip_2" {
  value = aws_instance.mvc_server_2.public_ip
}